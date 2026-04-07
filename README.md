# Standard Patterns

A curated collection of **26 C# design pattern implementations** — all runnable directly in [LINQPad](https://www.linqpad.net/). Each script is self-contained, thoroughly commented, and demonstrates a real-world scenario rather than a trivial toy example.

---

## Repository Overview

```mermaid
C4Context
    title Standard Patterns — Development Ecosystem

    Person(dev, "Developer", "Studies and experiments with design pattern examples")

    System(repo, "Standard Patterns", "26 annotated, runnable C# design\npattern scripts (.linq files)")

    System_Ext(linqpad, "LINQPad", "Interactive C# scripting & REPL\nenvironment")
    System_Ext(dotnet, ".NET 8 Runtime", "Executes scripts; provides BCL\n(records, events, generics, LINQ…)")
    System_Ext(nuget, "NuGet", "Optional packages\n(e.g. Microsoft.Extensions.DependencyInjection)")

    Rel(dev, linqpad, "Opens / runs .linq files in")
    Rel(dev, repo, "Reads, studies, and experiments with")
    Rel(linqpad, repo, "Loads scripts from")
    Rel(linqpad, dotnet, "Compiles and executes on")
    Rel(linqpad, nuget, "Restores package references via")
```

---

## Quick Start

1. Install [LINQPad 8](https://www.linqpad.net/) (free edition is sufficient).
2. Clone or download this repository.
3. Open any `.linq` file in LINQPad and press **F5** to run.
4. Each script is entirely self-contained — no project setup required.

---

## Pattern Catalog

| Category | Count | Patterns |
|---|:---:|---|
| 🏗️ **Creational** | 5 | Abstract Factory · Builder · Factory Method · Prototype · Singleton |
| 🔗 **Structural** | 7 | Adapter · Bridge · Composite · Decorator · Facade · Flyweight · Proxy |
| 🎯 **Behavioral** | 11 | Chain of Responsibility · Command · Interpreter · Iterator · Mediator · Memento · Observer · State · Strategy · Template Method · Visitor |
| 🚀 **Modern / Enterprise** | 3 | Null Object · Repository · Specification |

---

## 🏗️ Creational Patterns

> Creational patterns abstract the instantiation process — giving you control over *which* objects get created, *who* creates them, and *how* they are assembled.

| Pattern | File | Demo Scenario |
|---|---|---|
| Abstract Factory | `AbstractFactoryPattern-01.linq` | UI theme switcher (Light / Dark component families) |
| Builder | `BuilderPattern-01.linq` | Fluent HTTP request builder |
| Factory Method | `FactoryMethodPattern-01.linq` | Multi-channel notification sender |
| Prototype | `PrototypePattern-01.linq` | Game unit spawner (deep clone) |
| Singleton | `SingletonPattern-01.linq` | Application configuration store |

### Abstract Factory

Provides an interface for creating **families** of related objects without specifying their concrete classes. Swap an entire product family (e.g., Light theme → Dark theme) by changing one factory.

```mermaid
classDiagram
    class IUiFactory {
        <<interface>>
        +ThemeName : string
        +CreateButton() IButton
        +CreateCheckbox() ICheckbox
        +CreateTextBox() ITextBox
    }
    class LightThemeFactory {
        +ThemeName = "light"
    }
    class DarkThemeFactory {
        +ThemeName = "dark"
    }
    class IButton { <<interface>> +Render() string }
    class ICheckbox { <<interface>> +Render() string }
    class ITextBox { <<interface>> +Render() string }
    class LightButton
    class LightCheckbox
    class LightTextBox
    class DarkButton
    class DarkCheckbox
    class DarkTextBox
    class ThemeRenderer {
        -_factories : Dictionary~string,IUiFactory~
        +RenderUi(themeName : string)
    }

    IUiFactory <|.. LightThemeFactory
    IUiFactory <|.. DarkThemeFactory
    LightThemeFactory ..> LightButton : creates
    LightThemeFactory ..> LightCheckbox : creates
    LightThemeFactory ..> LightTextBox : creates
    DarkThemeFactory ..> DarkButton : creates
    DarkThemeFactory ..> DarkCheckbox : creates
    DarkThemeFactory ..> DarkTextBox : creates
    IButton <|.. LightButton
    IButton <|.. DarkButton
    ICheckbox <|.. LightCheckbox
    ICheckbox <|.. DarkCheckbox
    ITextBox <|.. LightTextBox
    ITextBox <|.. DarkTextBox
    ThemeRenderer --> IUiFactory : uses
```

### Builder

Separates the construction of a complex object from its representation. The fluent builder pattern (method chaining) is the dominant modern form.

```mermaid
classDiagram
    class HttpRequestBuilder {
        -_method : string
        -_url : string
        -_headers : Dictionary~string,string~
        -_body : string
        -_timeoutMs : int
        +WithMethod(method) HttpRequestBuilder
        +WithUrl(url) HttpRequestBuilder
        +WithHeader(key, value) HttpRequestBuilder
        +WithJsonBody(body) HttpRequestBuilder
        +WithTimeout(ms) HttpRequestBuilder
        +Build() HttpRequest
    }
    class HttpRequest {
        +Method : string
        +Url : string
        +Headers : Dictionary~string,string~
        +Body : string
        +TimeoutMs : int
    }
    class Director {
        +BuildGetRequest(url) HttpRequest
        +BuildPostRequest(url, body) HttpRequest
    }

    HttpRequestBuilder ..> HttpRequest : builds
    Director --> HttpRequestBuilder : directs
```

---

## 🔗 Structural Patterns

> Structural patterns deal with object composition — they describe how classes and objects can be combined to form larger structures.

| Pattern | File | Demo Scenario |
|---|---|---|
| Adapter | `AdapterPattern-01.linq` | Payment gateway integration (Stripe, PayPal, Square) |
| Bridge | `BridgePattern-01.linq` | Multi-channel message sending |
| Composite | `CompositePattern-01.linq` | File system tree (files and folders) |
| Decorator | `DecoratorPattern-01.linq` | Data stream processing pipeline |
| Facade | `FacadePattern-01.linq` | Home theater control system |
| Flyweight | `FlyweightPattern-01.linq` | Forest renderer (shared tree metadata) |
| Proxy | `ProxyPattern-01.linq` | Virtual, caching, and logging proxies |

### Adapter

Converts the interface of an existing class into another interface that clients expect. Lets classes work together that couldn't otherwise because of incompatible interfaces.

```mermaid
classDiagram
    class IPaymentProcessor {
        <<interface>>
        +ProviderName : string
        +Charge(amount, currency, token) PaymentResult
    }
    class StripePaymentProcessor {
        +ProviderName = "Stripe"
        +Charge(amount, currency, token) PaymentResult
    }
    class LegacyPayPalGateway {
        +MakePayment(amountInCents, currencyCode) Dictionary
    }
    class PayPalAdapter {
        -_gateway : LegacyPayPalGateway
        +ProviderName = "PayPal (adapted)"
        +Charge(amount, currency, token) PaymentResult
    }
    class ThirdPartySquareApi {
        +CreatePayment(request) SquareResponse
    }
    class SquareAdapter {
        -_api : ThirdPartySquareApi
        +ProviderName = "Square (adapted)"
        +Charge(amount, currency, token) PaymentResult
    }

    IPaymentProcessor <|.. StripePaymentProcessor
    IPaymentProcessor <|.. PayPalAdapter
    IPaymentProcessor <|.. SquareAdapter
    PayPalAdapter --> LegacyPayPalGateway : wraps (adapts)
    SquareAdapter --> ThirdPartySquareApi : wraps (adapts)
```

### Decorator

Attaches additional responsibilities to an object dynamically without modifying its class. Decorators can be stacked to compose behaviour.

```mermaid
classDiagram
    class IDataStream {
        <<interface>>
        +Write(data : string)
        +Read() string
    }
    class FileDataStream {
        -_filename : string
        +Write(data : string)
        +Read() string
    }
    class DataStreamDecorator {
        <<abstract>>
        #_wrapped : IDataStream
        +Write(data : string)
        +Read() string
    }
    class CompressionDecorator {
        +Write(data : string)
        +Read() string
    }
    class EncryptionDecorator {
        +Write(data : string)
        +Read() string
    }
    class LoggingDecorator {
        +Write(data : string)
        +Read() string
    }

    IDataStream <|.. FileDataStream
    IDataStream <|.. DataStreamDecorator
    DataStreamDecorator <|-- CompressionDecorator
    DataStreamDecorator <|-- EncryptionDecorator
    DataStreamDecorator <|-- LoggingDecorator
    DataStreamDecorator --> IDataStream : wraps
```

---

## 🎯 Behavioral Patterns

> Behavioral patterns are concerned with communication and responsibility between objects — how they interact and distribute work.

| Pattern | File | Demo Scenario |
|---|---|---|
| Chain of Responsibility | `ChainOfResponsibilityPattern-01.linq` | Expense approval pipeline |
| Command | `CommandPattern-01.linq` | Text editor with undo / redo |
| Interpreter | `InterpreterPattern-01.linq` | Boolean expression evaluator |
| Iterator | `IteratorPattern-01.linq` | Custom collection traversal |
| Mediator | `MediatorPattern-01.linq` | Chat room (decoupled participants) |
| Memento | `MementoPattern-01.linq` | Document version history |
| Observer | `ObserverPattern-01.linq` | Stock price monitor |
| State | `StatePattern-01.linq` | Order lifecycle state machine |
| Strategy | `StrategyPattern-01.linq` | Checkout discount engine |
| Template Method | `TemplateMethodPattern-01.linq` | Data import pipeline |
| Visitor | `VisitorPattern-01.linq` | Employee report generation |

### Observer

Defines a one-to-many dependency between objects so that when one object changes state, all its dependents are notified automatically. In C#, the language-level `event` keyword *is* the Observer pattern.

```mermaid
classDiagram
    class IStockObserver {
        <<interface>>
        +Update(symbol, price, change)
    }
    class StockPriceFeed {
        -_observers : List~IStockObserver~
        -_prices : Dictionary~string,decimal~
        +Subscribe(observer)
        +Unsubscribe(observer)
        +UpdatePrice(symbol, newPrice)
    }
    class DashboardDisplay {
        +Update(symbol, price, change)
    }
    class PriceAlertSystem {
        -_threshold : decimal
        +Update(symbol, price, change)
    }
    class PriceLogger {
        +Update(symbol, price, change)
    }
    class ModernStockFeed {
        +PriceChanged : EventHandler~StockPriceChangedEventArgs~
        +UpdatePrice(symbol, newPrice)
    }

    IStockObserver <|.. DashboardDisplay
    IStockObserver <|.. PriceAlertSystem
    IStockObserver <|.. PriceLogger
    StockPriceFeed --> IStockObserver : notifies *
    StockPriceFeed "1" o-- "0..*" IStockObserver : subscribes
```

### Strategy

Defines a family of algorithms, encapsulates each one, and makes them interchangeable. The strategy lets the algorithm vary independently from the clients that use it.

```mermaid
classDiagram
    class IDiscountStrategy {
        <<interface>>
        +Name : string
        +Calculate(orderTotal : decimal) decimal
    }
    class NoDiscount {
        +Name = "No Discount"
        +Calculate(orderTotal) decimal
    }
    class PercentageDiscount {
        -_percent : decimal
        +Name : string
        +Calculate(orderTotal) decimal
    }
    class FixedAmountDiscount {
        -_amount : decimal
        +Name : string
        +Calculate(orderTotal) decimal
    }
    class BuyOneGetOneDiscount {
        +Name = "BOGO"
        +Calculate(orderTotal) decimal
    }
    class CheckoutService {
        -_discount : IDiscountStrategy
        +SetDiscount(strategy)
        +Checkout(items) OrderResult
    }

    IDiscountStrategy <|.. NoDiscount
    IDiscountStrategy <|.. PercentageDiscount
    IDiscountStrategy <|.. FixedAmountDiscount
    IDiscountStrategy <|.. BuyOneGetOneDiscount
    CheckoutService --> IDiscountStrategy : delegates to
```

### Chain of Responsibility

Avoids coupling the sender of a request to its receiver by passing the request along a chain of handlers until one handles it (or it falls through).

```mermaid
flowchart LR
    Request([Expense Request\n$amount]) --> H1

    subgraph Chain
        H1["👤 Employee\nup to $100"]
        H2["🧑‍💼 Manager\nup to $1,000"]
        H3["🏢 Director\nup to $10,000"]
        H4["🏦 CFO\nup to $100,000"]
    end

    H1 -->|exceeds limit| H2
    H2 -->|exceeds limit| H3
    H3 -->|exceeds limit| H4
    H1 -->|approved| R([✅ Approved])
    H2 -->|approved| R
    H3 -->|approved| R
    H4 -->|approved| R
    H4 -->|exceeds limit| X([❌ Rejected])
```

### State

Allows an object to alter its behaviour when its internal state changes. The object will appear to change its class.

```mermaid
stateDiagram-v2
    [*] --> Pending : Order placed
    Pending --> Processing : Payment confirmed
    Processing --> Shipped : Dispatched
    Shipped --> Delivered : Received by customer
    Pending --> Cancelled : Customer cancels
    Processing --> Cancelled : Fraud detected
    Delivered --> [*]
    Cancelled --> [*]
```

---

## 🚀 Modern / Enterprise Patterns

> These patterns are not part of the original GoF catalogue but have become essential in contemporary .NET application development, particularly in layered and domain-driven architectures.

| Pattern | File | Demo Scenario |
|---|---|---|
| Null Object | `NullObjectPattern-01.linq` | Logging service (eliminate null checks) |
| Repository | `RepositoryPattern-01.linq` | Product catalogue (in-memory + SQL abstractions) |
| Specification | `SpecificationPattern-01.linq` | Composable product filters |

### Repository

Mediates between the domain and data-mapping layers using a collection-like interface. Business logic talks to `IRepository<T>` — never to a specific database technology.

```mermaid
classDiagram
    class IRepository~T~ {
        <<interface>>
        +GetById(id) T
        +GetAll() IEnumerable~T~
        +Find(predicate) IEnumerable~T~
        +Add(entity)
        +Update(entity)
        +Delete(id)
        +SaveChanges()
    }
    class InMemoryProductRepository {
        -_store : Dictionary~int,Product~
    }
    class SqlProductRepository {
        -_connectionString : string
    }
    class ProductService {
        -_repo : IRepository~Product~
        +GetDiscountedProducts(minRating) IEnumerable~Product~
        +AddProduct(product)
    }
    class Product {
        +Id : int
        +Name : string
        +Category : string
        +Price : decimal
        +Rating : double
        +IsActive : bool
    }

    IRepository <|.. InMemoryProductRepository
    IRepository <|.. SqlProductRepository
    ProductService --> IRepository : depends on abstraction
    IRepository ..> Product : manages
```

### Specification

Encapsulates a single business rule as a first-class object. Rules can be composed with AND, OR, and NOT to build complex, reusable query criteria — without touching the repository or service layer.

```mermaid
classDiagram
    class ISpecification~T~ {
        <<interface>>
        +IsSatisfiedBy(candidate : T) bool
        +And(other) ISpecification~T~
        +Or(other) ISpecification~T~
        +Not() ISpecification~T~
    }
    class CompositeSpecification~T~ {
        <<abstract>>
        +And(other) ISpecification~T~
        +Or(other) ISpecification~T~
        +Not() ISpecification~T~
    }
    class ActiveProductSpec
    class MinPriceSpec {
        -_min : decimal
    }
    class MaxPriceSpec {
        -_max : decimal
    }
    class MinRatingSpec {
        -_minRating : double
    }
    class CategorySpec {
        -_category : string
    }
    class AndSpecification~T~ {
        -_left : ISpecification~T~
        -_right : ISpecification~T~
    }
    class OrSpecification~T~ {
        -_left : ISpecification~T~
        -_right : ISpecification~T~
    }
    class NotSpecification~T~ {
        -_inner : ISpecification~T~
    }

    ISpecification <|.. CompositeSpecification
    CompositeSpecification <|-- ActiveProductSpec
    CompositeSpecification <|-- MinPriceSpec
    CompositeSpecification <|-- MaxPriceSpec
    CompositeSpecification <|-- MinRatingSpec
    CompositeSpecification <|-- CategorySpec
    ISpecification <|.. AndSpecification
    ISpecification <|.. OrSpecification
    ISpecification <|.. NotSpecification
```

---

## Design Pattern Relationships

The diagram below illustrates how the patterns across the repository relate to each other and to common architectural concerns.

```mermaid
mindmap
  root((Design Patterns))
    Creational
      Abstract Factory
        ::icon(fa fa-layer-group)
        Creates families of objects
      Builder
        Fluent construction of complex objects
      Factory Method
        Subclass decides which object to create
      Prototype
        Clone existing objects
      Singleton
        Single shared instance
    Structural
      Adapter
        Bridge incompatible interfaces
      Bridge
        Decouple abstraction from implementation
      Composite
        Tree structures part-whole
      Decorator
        Stack behaviour dynamically
      Facade
        Simplify a subsystem
      Flyweight
        Share fine-grained objects
      Proxy
        Control access to an object
    Behavioral
      Chain of Responsibility
        Pass request along a handler chain
      Command
        Encapsulate requests as objects
      Interpreter
        Grammar-driven expression evaluation
      Iterator
        Sequential access without exposing internals
      Mediator
        Centralise object communication
      Memento
        Capture and restore object state
      Observer
        Publish-subscribe notifications
      State
        Object behaviour driven by state
      Strategy
        Swappable algorithm family
      Template Method
        Algorithm skeleton with hooks
      Visitor
        Operations across an object structure
    Modern
      Null Object
        Eliminate null checks
      Repository
        Abstract data access layer
      Specification
        Composable business rules
```

---

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| [LINQPad](https://www.linqpad.net/) | 8+ | Free edition works for all scripts |
| .NET SDK | 8.0+ | Bundled with LINQPad 8 |
| NuGet | n/a | Package references are embedded in each `.linq` file |

---

## How Each Script Is Structured

Every `.linq` file follows the same layout:

```
┌─────────────────────────────────────────────────┐
│  Header comment block                            │
│   • Pattern name and GoF category               │
│   • Intent (one sentence)                       │
│   • When to use (bullet list)                   │
│   • Key participants                            │
│   • C# / .NET notes                            │
├─────────────────────────────────────────────────┤
│  void Main()                                    │
│   • Realistic demo wired up and executed        │
├─────────────────────────────────────────────────┤
│  Supporting types                               │
│   • Interfaces, classes, records, enums         │
│   • Grouped with section comments              │
└─────────────────────────────────────────────────┘
```

---

## References

- Gamma, Helm, Johnson, Vlissides — *Design Patterns: Elements of Reusable Object-Oriented Software* (GoF, 1994)
- Freeman & Robson — *Head First Design Patterns* (2nd ed., 2021)
- Evans — *Domain-Driven Design* (Specification pattern, 2003)
- Fowler & Evans — [*Specifications*](https://martinfowler.com/apsupp/spec.pdf) (2004)
- [Mermaid Diagramming](https://mermaid.js.org/) — diagrams used throughout this README
