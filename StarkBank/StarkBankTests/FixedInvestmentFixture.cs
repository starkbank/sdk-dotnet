using System;
using StarkBank;
using System.Threading;
using System.Collections.Generic;


namespace StarkBankTests
{
    public static class FixedInvestmentFixture
    {
        const int MaxPolls = 24;
        const int PollMillis = 5000;
        const int MaxReadAttempts = 3;

        public static FixedInvestment CreateActiveInvestment(long amount)
        {
            List<FixedInvestment> created = FixedInvestment.Create(new List<FixedInvestment> {
                new FixedInvestment(amount: amount, type: "deposit", tags: new List<string> { "dotnet-sdk", "test" })
            });
            return WaitForStatus(created[0].ID, "active");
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
    }
}
