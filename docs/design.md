## Use cases
- UC-01: Login
  - description: A user known to the system enters their predefined credentials and is logged in, if correct
  - steps:
    - system asks for username and password
    - user enters username and passwort
    - system verifies entered credentials against known users
    - system marks user as logged in for the current browser session, if credentials are correct
    - system displays a secure error message otherwise
    - continue with UC-03, if user accessed the login page explicitely by URL
    - continue with the previous page, if user was redirected to the login page
    - in any case, the menu of UC-07 changes after a user is logged in. Instead of the possibility to start the login, the name of the logged-in user and the possibility to start UC-08 are shown

- UC-02: Create event
  - description: A logged-in user creates a new event by entering all relevant data
  - steps:
    - if the user is not logged in, the user is redirected to UC-01
    - system asks for all relevant data needed to create an event (see data model)
      - start time defaults to the current date and time (in the user's local time zone)
      - end time defaults to the current date and time plus one hour (in the user's local time zone)
    - user enters the data (localized to the users browser settings for time zones)
    - system validates the data
    - if the data is invalid, an error is provided to the user, allowing the user to correct the data
    - if the data is valid, the system creates a new event with the provided data (stored in the applications format for time zones)
    - system redirects the user to UC-04 for the new event

- UC-03: List all events
  - description: An anoymous or logged-in user is shown a list with all existing events
  - steps:
    - system reads all existing events
    - system presents the events in a list, with
       - some of the data of this event (name, location, start time, end time)
       - the data is shown (localized to the users browser settings for time zones)
       - a button for continuing with UC-04 for this event
    - if the user is logged in, the system presents a button for starting UC-02 above the list of events

- UC-04: Show single event
  - description: An anonymous user is presented all data of a specific existing event, but only logged in users can also see the registrations for this event
  - steps:
    - system reads all data for the requested event
    - if the event does not exist, an error is shown, together with a button to continue with UC-03
    - system presents all data of the event to the user
    - the data is shown (localized to the users browser settings for time zones)
    - if the user is logged in, system also presents a list of registrations, including all of the relevant data for the registration
    - system presents a button for continuing with UC-05

- UC-05: Create registration for single event
  - description: A logged-in or anonymous user can enter a registration for a specific existing event
  - steps:
    - if the event does not exist, an error is shown, together with a button to continue with UC-03
    - system asks for all relevant data needed to create a registration (see data model)
    - user enters the data
    - system validates the data
    - if the data is invalid, an error is provided to the user, allowing the user to correct the data
    - if the data is valid, the system creates a new registration with the provided data, linked to the event
    - system redirects the user to UC-04 for the event

- UC-06: User provisioning
  - description: known users can be added to the system by an admin via command line tooling
  - steps
    - admin user starts a simple command line tool, providing necessary data for a new known user
    - system validates the data
    - if no data is provided, the usage of the tool is shown to the user
    - if invalid data is provided, and error is shown to the user
    - if valid data is provided, a new known user is created in the list of known users

- UC-07: Navigate the application
  - description: Users can quickly jump between the different features of the application by using a menu
  - steps
    - system shows a menu, that is always visible on the top of all pages
    - the menu contains only the following, that can be accessed without additional context information: UC-03, UC-02, and a session-dependent section:
      - when the user is anonymous: UC-01
      - when the user is logged in: the name of the user (non-interactive) and UC-08
    - user selects one of those use cases
    - system starts the use case

- UC-08: Logout
  - description: A logged-in user ends their current session
  - steps:
    - user clicks the logout option in the menu of UC-07
    - system signs the user out and clears the current session
    - system redirects the user to UC-03

## Data models
- known users
  - username (string, mandatory)
  - password (string, mandatory, encrypted)
- current user
	- logged in or anonymous (boolean, mandatory, anonymous is default)
    - username (string, optional)
- event
	- unique id (uuid, not consecutive)
    - name (string, mandatory, length < 100 characters)
	- description (string, mandatory, length < 500 characters)
	- location (string, mandatory, length < 100 characters)
	- start time (datetime in UTC, mandatory)
	- end time (datetime in UTC, mandatory, end time > start time)
- registration
	- unique id (uuid, not consecutive)
	- event id (cascade delete, if event is deleted)
    - name (string, mandatory, length < 100 characters)
	- phone number (string, optional, ITU's E.164 specification)
	- email address (string, optional, HTML5's simplified email validation pattern)

## Documentation
The following documentation is maintained as part of @README.md:
- operational documentation, e.g. how to
  - deploy the application
  - start/stop the application
  - create known users
  - manually read and update data in the database

Because of the nature of a prototype, the following documentation is omitted on purpose:
- user documentation, i.e. how to use the web application
- developer documentation, e.g. how to extend the application or details of the implementation