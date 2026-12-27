I built DVLD in C# to manage driving licence applications, from booking driving tests to issuing licences.  It also covers renewals and replacements.

I used a three-tier architecture.  The Windows Forms front end calls the Business Logic Layer, which handles the licensing rules.  The Data Access Layer uses ADO.NET to read from and write to SQL Server.

I’d finished the database design and both back-end layers when I moved to London.  I paused work on the front end after switching to a MacBook because Windows Forms doesn’t run natively on macOS.  I’ve since started learning web development so I can build a web interface and connect it to the existing back end through an API.
