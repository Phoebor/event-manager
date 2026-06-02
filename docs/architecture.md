## Architectural principles
- ARP-01: reuse as much as possible from the ASP.NET Core
- ARP-02: have placeholders for patterns or technologies, that would be used after leaving a prototype stage
- ARP-03: respect the prototype / time constraint (most important)

## Architectural decision record (ADR)
- ADR-01: Which web application framework to use for frontend?
  - requirements
  	- no reactive UI required
  	- no reuseable components required
  - alternatives
  	- ASP.NET Core Razor Pages (optional with Bootstrap and/or jQuery)
  	- Blazor
  	- Angular
  - decisions
  	- Razor Pages is enough for prototype
  	- use Bootstrap for default styling

- ADR-02: Where to execute business logic?
  - requirements
  	- none
  - alternatives
  	- MVC
  	- microservices
  - decisions
  	- MVC is enough for prototype

- ADR-03: Where to store data?
  - requirements
  	- data is highly structured and has fix format
  	- no scaling needed
  	- data should be persisted
  - alternatives
    - EF Core in memory
    - external SQLlite in file
    - external NoSQL database
  - decisions
  	- in memory is not suited, would lose data
    - SQLite is enough for prototype
    - no automatic migrations
    - EnsureCreated() for empty database, if not handled separately by other components (e.g. ASP.NET Core Identity)

- ADR-04: How to map data from/to database?
  - requirements
  	- none
  - alternatives
    - no ORM
    - EF Core ORM
  - decisions
  	- EF Core ORM, because it's secure and allows fast development

- ADR-05: How to implement login?
  - requirements
  	- login, nothing else
  - alternatives
  	- fake login (no verification)
  	- static login (hardcoded users)
  	- login with ASP.NET Core Identity
  	- login with external IdP
  - decision
  	- login with database of known users and ASP.NET Core Identity is enough for prototype

- ADR-06: How to protect the web application from attacks?
  - requirements
    - none given
  - alternatives
  	- TLS for protecting user data
  	- input validation
  	- input sanitation
  	- output encoding for protection against
    	- SQL injection
    	- HTML injection
    	- XSS
  	- protection against CSRF
  - decisions
  	- no TLS for prototype
  	- Model Binding + Data Annotations for input validation
  	- not input sanitation, since not part of ASP.NET Core
  	- Entity Framework Core LINQ queries for SQL injection
  	- Automatic HTML Encoding in Razor against HTML injection and XSS
  	- Razor Pages Antiforgery Tokens against CSRF

- ADR-07: Where to run the application?
  - requirements
     - none given
  - alternatives
   - locally, as binary on Windows 11
   - locally, as docker container
   - cloud, as docker container
  - decisions
   - locally as binary on Windows 11 is enough for prototype

- ADR-08: How to route to the pages?
  - decisions:
    - for all pages that show a list of all instances of an entity: /entity
    - for all pages, that show a specific instance of an entity: /entity/{id}
    - for all pages, that perform an action on a specific instance of an entity: /entity/{id}/action

- ADR-09: How many other NFRs to implement?
  - alternatives
  	- none
  	- basic logging
  	- full blown testing, performance, observability, etc.
   - decisions
  	- basic logging to console and file is in scope for a prototype
      - ASP.NET Core's built-in ILogger
      - log sinks for both the console and a daily rolling file
      - active log level set to info
      - default log messages from all framework components
      - custom log messages on info for major actions (new entity created, existing entity read) in custom code
      - custom log message on info with the browser URL once the server has started and can serve requests
  	- no unit or automated testing is in scope
  	- no further NFRs are in scope

- ADR-10: How are admin tasks handled?
  - decisions
    - reachable via command line only, not exposed via web app
    - code is part of the main app

- ADR-11: How are secrets stored (e.g. for database connection)
  - decisions
    - stored in local file called "appsettings.Local.json"
    - the file is ignored in version control

- ADR-12: How are value-type form properties typed when a JavaScript default is needed?
  - context
    - ASP.NET Core tag helpers render non-nullable value types (e.g. `DateTime`) using their .NET default value (e.g. `0001-01-01T00:00`) as the HTML `value` attribute
    - a non-empty `value` attribute prevents JavaScript from detecting "no value set" and applying a client-side default
  - decisions
    - use nullable types (e.g. `DateTime?`) for any `[BindProperty]` where the initial value should be unset on GET, allowing JavaScript to fill in a default
    - `[Required]` on a nullable type still enforces that the user must supply a value on POST