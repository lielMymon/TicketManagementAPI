1. Define data models for each event type, where `customerId` is unique per user, `ticketId` remains unique throughout the ticket lifecycle, and `eventId` identifies each event (many-to-one relationship).
- Implement a three-tier architecture: Controller, Service, and Repository.
- The Controller handles incoming HTTP requests.
- The Service manages business logic, validation, and calculations.
- The Repository handles database interactions.
- When processing an event, check whether the `ticketId` exists; update the existing ticket or create a new one based on the `type` and `status`.
- Use transactions to handle potential failures between save and publish stages, ensuring all-or-nothing execution.
- Generate logs at every stage of the ticket lifecycle, including a description, `ticketId`, and `eventId`.

2. select top 10 
   from Tickets
   where CustomerId = 'someCustomerId'
   order by UpdatedAt

   create index on the CustomerId.

3. The code creates two events with the same `eventId`, which should be unique for each one. The condition should be changed to `!=`.

The code saves to the database first and only then publishes to RabbitMQ; this will lead to duplicates and potentially even failures even if the issue mentioned above is resolved. Therefore, the code should first publish to RabbitMQ and only then perform the database save synchronously.
