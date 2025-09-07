# Select Technology Stack and Communication Patterns

Date: 2022-09-05

## Status

Accepted

## Context

The LeetU project is a REST API for student management, designed to demonstrate clean architecture principles while being educational and maintainable. The project aims to achieve scalability to handle growing data volumes, maintainability for long-term evolution, and developer productivity through efficient tooling and practices.

## Decision Drivers

- Scalability: Ability to handle increasing numbers of students, courses, and concurrent requests
- Maintainability: Ease of updating and extending the system over time
- Developer Productivity: Rapid development, debugging, and deployment capabilities
- Educational Value: Showcase modern .NET development practices
- Ecosystem Maturity: Access to robust libraries and community support

## Considered Options

### Technology Framework
- .NET: Mature ecosystem, strong performance, extensive tooling
- Node.js: JavaScript ecosystem, fast development, but less type safety
- Java Spring: Enterprise-grade, but heavier learning curve

### Service Communication
- REST API: Stateless, widely adopted, simple to implement
- GraphQL: Flexible queries, but adds complexity
- SOAP: Structured, but verbose and less modern

### Data Access and ORM
- Entity Framework 6: Mature, feature-rich, good for relational data
- Entity Framework Core: Cross-platform, but less features than EF6
- Dapper: Lightweight, high performance, but requires more manual coding

## Decision Outcome

We selected the .NET stack as the primary technology framework, REST API for service communication, and Entity Framework 6 for data access and ORM.

## Consequences

**Positive Outcomes:**
- .NET provides strong typing, performance, and tooling that enhance developer productivity
- REST API ensures interoperability and simplicity in service communication
- Entity Framework 6 offers comprehensive ORM features for maintainable data access

**Negative Outcomes:**
- .NET is primarily Windows-centric, limiting cross-platform deployment options
- REST may require multiple calls for complex data retrieval scenarios
- Entity Framework 6 has some performance overhead compared to micro-ORMs

This decision establishes a solid technological foundation for the LeetU project, supporting its goals of scalability, maintainability, and developer productivity.