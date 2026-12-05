# Mistake Log

Log **every** mistake, including in problems you eventually solved. Re-solve or re-test from scratch (without looking at old work) after **7 days** and **30 days**, in the Saturday slot.

Result: ✅ solved alone in ≤ 25 min · ⚠️ solved alone but slow or buggy · ❌ needed the approach

---

## 1. DSA

| # | Date | Problem | Pattern | Result | Time | Why I missed it / lesson | Re-solve 7d | Re-solve 30d |
|---|---|---|---|---|---|---|---|---|
| 1 | | Two Sum | | | | | | |
| 2 | | Contains Duplicate | | | | | | |
| 3 | | Valid Anagram | | | | | | |

---

## 2. SeatHub / .NET concepts

| # | Date | Where | Topic | What I thought | What's actually true | Lesson | Fixed | Re-test 7d | Re-test 30d |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 2026-12-05 | M1 · `GET /api/events/{id:guid}` | Routing / route constraints | `/api/events/nonGuid` returned an empty 404 because the action returns `ActionResult<Event>` and I returned a string | The `:guid` constraint fails, so **no endpoint matches** and routing returns 404 **before the controller runs**. My `NotFound("...")` was never reached. Returning a string from `ActionResult<Event>` works fine. | Prove a theory before writing it down: a breakpoint in the action shows whether it runs at all. Routing failure = 404 (empty), model binding failure = 400. | ✅ | 2026-12-12 | 2027-01-04 |
| 2 | 2026-12-05 | M1 · `SeatHub.Api.http` | Testing | My "valid Guid that doesn't exist" request tested the `NotFound` branch | The Guid had **7** hex characters in its first block instead of 8, so it wasn't a valid Guid. It hit the route constraint like `nonGuid` did, and my two 404 tests were testing the same thing. | A test that passes for the wrong reason. **Always check the body, not just the status code.** | ✅ | 2026-12-12 | 2027-01-04 |
| 3 | 2026-12-05 | M1 · `EventsController` static list | In-memory state / scaling out | The static list's problems were only thread safety and losing data on restart | A static field lives **per process**. With 2+ servers behind a load balancer, each has its **own** list: a POST on server A is invisible on server B. This is the main reason shared state goes in a database or Redis. | In-memory state (static fields, `MemoryCache`, singletons) is never shared between instances. Ask *"what happens with 2 servers?"* about every piece of state. Comes back in W20 when SeatHub scales to 2 tasks. | ✅ | 2026-12-12 | 2027-01-04 |

---

## Patterns I keep missing

Fill this in on Saturdays. If the same pattern shows up 3 times, spend next Sunday's Learn slot on it.

| Pattern | Times missed | Where |
|---|---|---|
| Concluding without verifying (status code only, no breakpoint, no body check) | 2 | SeatHub #1, #2 |
| Thinking about one server only (forgetting scale-out) | 1 | SeatHub #3 |
