using Xunit;
using StarkBank;
using StarkCore;
using System;
using System.Linq;
using System.Collections.Generic;


namespace StarkBankTests
{
    public class EventTest
    {
        public readonly StarkBank.User user = TestUser.SetDefaultProject();
        public readonly string Content = "{\"event\": {\"attempt\": 0, \"created\": \"2026-12-18T19:51:53.538191+00:00\", \"delivered\": null, \"deliveredTo\": [], \"dependencyId\": null, \"id\": \"4674945324417024\", \"log\": {\"authentication\": \"\", \"created\": \"2026-12-18T19:50:20.462731+00:00\", \"errors\": [], \"id\": \"5865910508191744\", \"invoice\": {\"amount\": 12591, \"brcode\": \"00020101021226890014br.gov.bcb.pix2567brcode-h.sandbox.starkinfra.com/v2/7162a22bb40142a8a2b7f96a889e0b735204000053039865802BR5925Empresa Mock 20018183 Ltd6009Sao Paulo62070503***6304D97C\", \"created\": \"2026-12-18T19:50:20.457191+00:00\", \"descriptions\": [], \"discountAmount\": 0, \"discounts\": [], \"displayDescription\": \"\", \"due\": \"2026-12-20T19:50:20.073155+00:00\", \"expiration\": 1, \"fee\": 0, \"fine\": 0.0, \"fineAmount\": 0, \"id\": \"4740010601349120\", \"interest\": 0.0, \"interestAmount\": 0, \"link\": \"https://starkv2.sandbox.starkbank.com/invoicelink/7162a22bb40142a8a2b7f96a889e0b73\", \"metadata\": {}, \"name\": \"Sim\", \"nominalAmount\": 12591, \"pdf\": \"https://sandbox.api.starkbank.com/v2/invoice/7162a22bb40142a8a2b7f96a889e0b73.pdf\", \"reversalDisplayDescription\": \"\", \"rules\": [], \"splits\": [], \"status\": \"created\", \"tags\": [], \"taxId\": \"883.444.530-97\", \"transactionIds\": [], \"updated\": \"2026-12-18T19:50:24.635742+00:00\"}, \"type\": \"created\"}, \"nextAttemptTime\": \"2026-12-18T19:51:53.538191+00:00\", \"subscription\": \"invoice\", \"workspaceId\": \"6341320293482496\"}}";
        public readonly string GoodSignature = "MEUCIEswQEcczGFzK6GUYodbxPnI9/7NhTWNImlCzxw40b5TAiEA+6Qhkcd1JhSHMAaCSIdPRL6sUb7V1gu/Y1pwKzMus5A=";
        public readonly string BadSignature = "MEUCIQDOpo1j+V40DNZK2URL2786UQK/8mDXon9ayEd8U0/l7AIgYXtIZJBTs8zCRR3vmted6Ehz/qfw1GRut/eYyvf1yOk=";

        [Fact]
        public void QueryGetUpdateAndDelete()
        {
            List<Event> events = Event.Query(limit: 101, isDelivered: false).ToList();
            Assert.Equal(101, events.Count);
            Assert.True(events.First().ID != events.Last().ID);
            foreach (Event eventObject in events)
            {
                TestUtils.Log(eventObject);
                Assert.NotNull(eventObject.ID);
                Assert.False(eventObject.IsDelivered);
            }
            Event undeliveredEvent = events.First();
            Event getEvent = Event.Get(undeliveredEvent.ID);
            Assert.Equal(getEvent.ID, undeliveredEvent.ID);
            Event updateEvent = Event.Update(id: getEvent.ID, isDelivered: true);
            Assert.Equal(getEvent.ID, updateEvent.ID);
            Assert.True(updateEvent.IsDelivered);
            Event deleteEvent = Event.Delete(getEvent.ID);
            Assert.Equal(getEvent.ID, deleteEvent.ID);
            TestUtils.Log(getEvent);
        }

        [Fact]
        public void QueryAndAttempt()
        {
            List<Event> events = Event.Query(limit: 2, isDelivered: false).ToList();
            Assert.Equal(2, events.Count);
            foreach (Event eventObject in events)
            {
                List<Event.Attempt> attempts = Event.Attempt.Query(limit: 1, eventIds: new List<string> { eventObject.ID }).ToList();
                foreach (Event.Attempt attempt in attempts)
                {
                    Event.Attempt attemptGet = Event.Attempt.Get(attempt.ID);
                    Assert.Equal(attempt.ID, attemptGet.ID);
                }
            }
        }

        [Fact]
        public void Page()
        {
            List<string> ids = new List<string>();
            List<Event> page;
            string cursor = null;
            for (int i = 0; i < 2; i++)
            {
                (page, cursor) = Event.Page(limit: 5, cursor: cursor);
                foreach (Event entity in page)
                {
                    Assert.DoesNotContain(entity.ID, ids);
                    ids.Add(entity.ID);
                }
                if (cursor == null)
                {
                    break;
                }
            }
            Assert.True(ids.Count == 10);
        }

        [Fact]
        public void ParseWithRightSignature()
        {
            Event parsedEvent = Event.Parse(Content, GoodSignature);
            Assert.NotNull(parsedEvent.ID);
            Assert.NotNull(parsedEvent.Log);
            TestUtils.Log(parsedEvent);
        }

        [Fact]
        public void ParseWithWrongSignature()
        {
            try {
                Event parsedEvent = Event.Parse(Content, BadSignature);
            } catch (StarkCore.Error.InvalidSignatureError e) {
                TestUtils.Log(e);
                return;
            }
            throw new Exception("failed to raise InvalidSignatureError");
        }

        [Fact]
        public void ParseWithMalformedSignature()
        {
            try
            {
                Event parsedEvent = Event.Parse(Content, "something is definitely wrong");
            }
            catch (StarkCore.Error.InvalidSignatureError e)
            {
                TestUtils.Log(e);
                return;
            }
            throw new Exception("failed to raise InvalidSignatureError");
        }
    }
}
