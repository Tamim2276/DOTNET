# Encapsulation

Encapsulation means keeping data safe inside a class and controlling how other code can use or change that data.

In this example, the `BankAccount` class keeps the account balance private. Other code cannot change the balance directly. It must use methods like `Deposit()` and `Withdraw()`.

This is useful because the class can protect its own data. For example, it can stop someone from withdrawing more money than the account has.

## Simple Idea

- Private fields hide important data.
- Public properties or methods give controlled access.
- The class decides what changes are allowed.

So encapsulation is like saying: "You can use this object, but only through the safe rules it provides."
