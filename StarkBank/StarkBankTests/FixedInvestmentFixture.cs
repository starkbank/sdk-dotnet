using System;
using StarkBank;
using System.Linq;
using System.Threading;
using System.Collections.Generic;


namespace StarkBankTests
{
    public static class FixedInvestmentFixture
    {
        const int MaxPolls = 24;
        const int PollMillis = 5000;
        const int MaxReadAttempts = 3;
        static readonly HashSet<string> FinalStatuses = new HashSet<string> { "failed", "voided" };

        public static FixedInvestment CreateActiveInvestment(long amount)
        {
            List<FixedInvestment> created = FixedInvestment.Create(new List<FixedInvestment> {
                new FixedInvestment(amount: amount, type: "deposit", tags: new List<string> { "dotnet-sdk", "test" })
            });
            Console.WriteLine($"created investment {created[0].ID}");
            return WaitForStatus(created[0].ID, "active");
        }

        public static void WithdrawAll(List<string> ids)
        {
            List<Dictionary<string, object>> withdrawals = new List<Dictionary<string, object>>();
            foreach (string id in ids)
            {
                WaitForStatus(id, "active");
                WaitForWithdrawals(id);
                withdrawals.Add(Withdrawal(id, 0));
            }
            FixedInvestment.Patch(withdrawals);
            Console.WriteLine($"withdrew everything from investments [{string.Join(", ", ids)}]");
        }

        public static Dictionary<string, object> Withdrawal(string id, long remainingAmount)
        {
            return new Dictionary<string, object> {
                { "id", id },
                { "amount", remainingAmount }
            };
        }

        public static FixedInvestment WaitForStatus(string id, string status)
        {
            return WaitForStatus(id, status, () => FixedInvestment.Get(id), PollMillis);
        }

        public static FixedInvestment WaitForStatus(string id, string status, Func<FixedInvestment> fetch, int sleepMillis)
        {
            // investments change status asynchronously, ~25s in sandbox for both "active" and "voided"; the limit counts
            // polls instead of wall-clock time so that one stalled connection does not use up the whole wait
            for (int poll = 0; poll < MaxPolls; poll++)
            {
                try
                {
                    FixedInvestment investment = fetch();
                    if (status == investment.Status)
                    {
                        return investment;
                    }
                    if (FinalStatuses.Contains(investment.Status))
                    {
                        throw new Exception($"investment {id} ended {investment.Status} instead of {status}");
                    }
                }
                catch (Exception error)
                {
                    if (!IsConnectTimeout(error))
                    {
                        throw;
                    }
                }
                Thread.Sleep(sleepMillis);
            }
            throw new Exception($"investment {id} did not reach {status} in {MaxPolls} polls");
        }

        public static void WaitForWithdrawals(string id)
        {
            for (int poll = 0; poll < MaxPolls; poll++)
            {
                if (!HasPendingWithdrawal(id))
                {
                    return;
                }
                Thread.Sleep(PollMillis);
            }
            throw new Exception($"investment {id} still had a pending withdrawal after {MaxPolls} polls");
        }

        public static void RetryRead(Action read)
        {
            // read-only tests have no side effects, so a connection that never opened only means running them again;
            // tests that create or patch never go through here, since repeating them could duplicate a write.
            // Assertions inside "read" must be try/catch or plain Assert.* calls: Assert.Throws would wrap a
            // connect timeout in an assertion failure that is no longer retryable
            for (int attempt = 1; attempt < MaxReadAttempts; attempt++)
            {
                try
                {
                    read();
                    return;
                }
                catch (Exception error) when (IsConnectTimeout(error))
                {
                    Console.WriteLine("sandbox unreachable, retrying");
                }
            }
            read();
        }

        public static bool IsConnectTimeout(Exception error)
        {
            // the core catches every transport failure, keeps only its message and rethrows it as
            // StarkCore.Error.UnknownError, so the message is all that tells a connection that never opened
            // ("... timed out" from the OS, or "A task was canceled" when HttpClient's own 100s timeout fires first)
            // from a refused connection, a DNS failure or an API error, none of which are retried. The core cannot
            // tell a connect timeout from a read timeout; that is harmless here because only GETs get retried
            for (Exception cause = error; cause != null; cause = cause.InnerException)
            {
                if (!(cause is StarkCore.Error.UnknownError))
                {
                    continue;
                }
                string message = cause.Message.ToLowerInvariant();
                if (message.Contains("timed out") || message.Contains("task was canceled")
                    || message.Contains("did not properly respond"))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasPendingWithdrawal(string id)
        {
            // a withdrawal keeps the investment "active" while it is processed, and the API rejects a new withdrawal
            // with invalidRequest until it ends, so a pending one is a "withdrawing" log not yet matched by a
            // "withdrawn" log; logs are listed through Page so that a failed request raises here instead of inside a
            // lazy enumerator
            int pending = 0;
            string cursor = null;
            do
            {
                List<FixedInvestment.Log> logs;
                try
                {
                    (logs, cursor) = FixedInvestment.Log.Page(cursor: cursor, investmentIds: new List<string> { id });
                }
                catch (Exception error) when (IsConnectTimeout(error))
                {
                    Console.WriteLine($"logs of investment {id} unreachable, retrying");
                    return true;
                }
                pending += logs.Count(log => log.Type == "withdrawing") - logs.Count(log => log.Type == "withdrawn");
            } while (cursor != null);
            return pending > 0;
        }
    }
}
