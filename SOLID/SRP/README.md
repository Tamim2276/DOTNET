# Single Responsibility Principle (SRP)

The Single Responsibility Principle says that a class should have only one responsibility, or one reason to change.

In simple words:

- one class = one job
- if a class starts doing too many things, it becomes harder to understand and maintain

## Why SRP helps

SRP makes code easier to work with because:

- it is easier to read
- it is easier to test
- it is easier to change without breaking other features
- it reduces bugs caused by large, overloaded classes

For example, if one class handles report creation, file saving, and email sending, a change in any of those parts forces you to edit the same class.
With SRP, each part is separated, so changes stay local.

## How to ensure SRP

To follow SRP, ask these questions:

1. Does this class do more than one thing?
2. If one feature changes, will this class need to change for unrelated reasons?
3. Can I split this class into smaller classes with clear names?

Good signs that SRP is being followed:

- class names describe one responsibility
- methods stay small and focused
- business logic, file handling, and notification logic live in different classes
- each class can be tested independently

## In this example

The folder contains two versions:

- `WithOutSrp.cs` shows a class that does multiple jobs in one place
- `WithSrp.cs` splits those jobs into separate classes like report building, formatting, saving, and notification

## Simple rule

If you can describe a class with "and" too many times, it probably needs to be split.
