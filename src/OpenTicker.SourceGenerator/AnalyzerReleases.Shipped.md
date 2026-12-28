## Release 2.5.2

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|--------------------
TQ001   | OpenTicker.SourceGenerator | Error | Class should be public or internal to be used with [TickerFunction]
TQ002   | OpenTicker.SourceGenerator | Error | Method should be public or internal to be used with [TickerFunction]
TQ003   | OpenTicker.SourceGenerator | Error | Invalid cron expression
TQ004   | OpenTicker.SourceGenerator | Error | Missing function name in [TickerFunction] attribute
TQ005   | OpenTicker.SourceGenerator | Error | Duplicate function name across [TickerFunction] methods
TQ006   | OpenTicker.SourceGenerator | Warning | Multiple constructors detected - first constructor will be used unless [OpenTickerConstructor] attribute is specified
TQ007   | OpenTicker.SourceGenerator | Error | Abstract class contains [TickerFunction] methods
TQ008   | OpenTicker.SourceGenerator | Error | Nested class contains [TickerFunction] methods - only allowed in top-level classes
TQ009   | OpenTicker.SourceGenerator | Error | Invalid TickerFunction parameter - only TickerFunctionContext, TickerFunctionContext<T>, CancellationToken, or no parameters allowed
TQ010   | OpenTicker.SourceGenerator | Error | Multiple constructors with [OpenTickerConstructor] attribute - only one constructor can be marked