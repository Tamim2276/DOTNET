# Interface Segregation Principle (ISP)

The Interface Segregation Principle says that a class should not be forced to depend on methods it does not use.

In simple words:

- keep interfaces small and focused
- split large interfaces into smaller ones
- let each class implement only what it really needs

## Why ISP helps

ISP makes code cleaner and easier to work with because:

- classes are not forced to implement useless methods
- code becomes easier to read and maintain
- changes stay smaller and safer
- classes are easier to test

This principle is useful when one big interface tries to do too many things, like print, scan, and fax in the same contract.

## How to ensure ISP

To follow ISP, ask these questions:

1. Does this interface contain methods that some classes do not need?
2. Can I split this interface into smaller, focused interfaces?
3. Will a class be forced to throw exceptions or use empty methods if it implements this interface?

Good signs that ISP is being followed:

- interfaces are small and specific
- classes only implement the methods they actually need
- unrelated behavior is separated into different contracts
- the code does not need dummy or unsupported methods

## In this example

The folder contains two code samples:

- `WithoutIsp.cs` shows one big interface with `Print`, `Scan`, and `Fax`
- `WithIsp.cs` splits the work into smaller interfaces like `IPrinter` and `IScanner`

### Without ISP

In the bad version, `OldPrinter` is forced to implement `Scan()` and `Fax()` even though it cannot use them.
That makes the class depend on methods it does not need.

### With ISP

In the better version, each class depends only on the interface it needs.
`SimplePrinter` only prints, and `BasicScanner` only scans.

## Simple rule

If a class has to implement methods it never uses, the interface is probably too large.
