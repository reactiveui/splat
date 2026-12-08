// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

using Splat.Common.Test;

namespace Splat.Tests.Aot;

/// <summary>AOT compatibility tests for core Splat functionality.</summary>
[NotInParallel] // Uses Locator/AppLocator and resolver scopes; keep serialized to avoid cross-fixture interference.
[SuppressMessage(
    "Trimming",
    "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code",
    Justification = "Testing Purposes")]
[SuppressMessage(
    "AOT",
    "IL3050:Calling members annotated with 'RequiresDynamicCodeAttribute' may break functionality when AOT compiling.",
    Justification = "Testing Purposes")]
public class CoreAotCompatibilityTests
{
    /// <summary>The contract name used when registering a service via a factory delegate.</summary>
    private const string FactoryContract = "factory";

    /// <summary>The contract name used when registering and querying a named service.</summary>
    private const string Contract = "contract";

    /// <summary>The format string for a log message with a single argument.</summary>
    private const string SimpleMessageFormat = "Simple message {0}";

    /// <summary>The format string for a log message with two arguments.</summary>
    private const string TwoArgsFormat = "Two args: {0} {1}";

    /// <summary>The format string for a log message with three arguments.</summary>
    private const string ThreeArgsFormat = "Three args: {0} {1} {2}";

    /// <summary>The expected number of registrations when two services are registered.</summary>
    private const int ExpectedTwoRegistrations = 2;

    /// <summary>The number of resolution iterations performed by each task in the concurrency test.</summary>
    private const int ConcurrentIterationsPerTask = 100;

    /// <summary>The lock guarding access to the shared exception list during concurrent execution.</summary>
    private readonly Lock _exceptionsLock = new();

    /// <summary>The scope that isolates the <see cref="AppLocator"/> state for each test.</summary>
    private AppLocatorScope? _appLocatorScope;

    /// <summary>Interface for testing dependency injection.</summary>
    private interface ITestInterface
    {
        /// <summary>Gets a test value.</summary>
        /// <returns>A test string.</returns>
        string GetValue();
    }

    /// <summary>Setup method to initialize AppLocatorScope before each test.</summary>
    [Before(Test)]
    public void SetUpAppLocatorScope() => _appLocatorScope = new();

    /// <summary>Teardown method to dispose AppLocatorScope after each test.</summary>
    [After(Test)]
    public void TearDownAppLocatorScope()
    {
        _appLocatorScope?.Dispose();
        _appLocatorScope = null;
    }

    /// <summary>Test that basic service registration and resolution works in AOT scenarios.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BasicServiceRegistrationWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        // Register services using factory methods (AOT-safe)
        resolver.RegisterConstant<ILogger>(new DebugLogger());
        resolver.RegisterConstant<ILogManager>(new DefaultLogManager(resolver));
        resolver.Register<IEnableLogger>(static () => new TestService());

        // Verify services can be resolved
        var logger = resolver.GetService<ILogger>();
        var logManager = resolver.GetService<ILogManager>();
        var enableLogger = resolver.GetService<IEnableLogger>();

        using (Assert.Multiple())
        {
            await Assert.That(logger).IsNotNull();
            await Assert.That(logManager).IsNotNull();
            await Assert.That(enableLogger).IsNotNull();
            await Assert.That(logger).IsTypeOf<DebugLogger>();
            await Assert.That(logManager).IsTypeOf<DefaultLogManager>();
            await Assert.That(enableLogger).IsTypeOf<TestService>();
        }
    }

    /// <summary>Test that all registration mixins work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegistrationMixinsWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        // Test all registration methods
        resolver.Register<ITestInterface>(static () => new TestImplementation());
        resolver.RegisterConstant<ILogger>(new DebugLogger());
        resolver.RegisterLazySingleton<ILogManager>(() => new DefaultLogManager(resolver));

        // Fluent registration
        _ = resolver.RegisterAnd<IEnableLogger>(static () => new TestService())
                .RegisterConstantAnd<ITestInterface>(new TestImplementation())
                .RegisterLazySingletonAnd<ILogger>(static () => new ConsoleLogger());

        // All services should resolve
        var testInterface = resolver.GetService<ITestInterface>();
        var logger = resolver.GetService<ILogger>();
        var logManager = resolver.GetService<ILogManager>();
        var enableLogger = resolver.GetService<IEnableLogger>();

        using (Assert.Multiple())
        {
            await Assert.That(testInterface).IsNotNull();
            await Assert.That(logger).IsNotNull();
            await Assert.That(logManager).IsNotNull();
            await Assert.That(enableLogger).IsNotNull();
        }
    }

    /// <summary>Test that service callbacks work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbacksWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        var callbackTriggered = false;

        using var subscription = resolver.ServiceRegistrationCallback(
            typeof(ILogger),
            null,
            _ => callbackTriggered = true);

        resolver.RegisterConstant<ILogger>(new DebugLogger());

        await Assert.That(callbackTriggered).IsTrue();
    }

    /// <summary>Test that logging functionality works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoggingWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());
        resolver.RegisterConstant<ILogManager>(new DefaultLogManager(resolver));
        using var resolveInner = resolver.WithResolver();

        var logger = resolver.GetService<ILogManager>()?.GetLogger<CoreAotCompatibilityTests>();
        await Assert.That(logger).IsNotNull();

        // Logging methods shouldn't throw in AOT
        await Assert.That(() =>
        {
            RequiredValue.Of(logger).Debug("Test debug message");
            logger.Info("Test info message");
            logger.Warn("Test warning message");
            logger.Error("Test error message");
            logger.Fatal("Test fatal message");
        }).ThrowsNothing();
    }

    /// <summary>Test that mode detection works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModeDetectionWorksWithAot()
    {
        var modeDetector = new DefaultModeDetector();

        var inUnitTest = modeDetector.InUnitTestRunner();
        using (Assert.Multiple())
        {
            await Assert.That(inUnitTest).IsNotNull();
            await Assert.That(RequiredValue.Of(inUnitTest)).IsTrue(); // We're running in a unit test
        }
    }

    /// <summary>Test that lazy singleton registration works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LazySingletonWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        var creationCount = 0;

        resolver.RegisterLazySingleton<IEnableLogger>(() =>
        {
            creationCount++;
            return new TestService();
        });

        var service1 = resolver.GetService<IEnableLogger>();
        var service2 = resolver.GetService<IEnableLogger>();

        using (Assert.Multiple())
        {
            await Assert.That(service1).IsNotNull();
            await Assert.That(service2).IsNotNull();
            await Assert.That(service1).IsSameReferenceAs(service2); // Should be the same instance
            await Assert.That(creationCount).IsEqualTo(1); // Created once
        }
    }

    /// <summary>Test that unregistering services works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceUnregistrationWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());

        var logger1 = resolver.GetService<ILogger>();
        await Assert.That(logger1).IsNotNull();

        resolver.UnregisterCurrent<ILogger>();
        var logger2 = resolver.GetService<ILogger>();

        await Assert.That(logger2).IsNull();
    }

    /// <summary>Test that target framework extensions work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TargetFrameworkExtensionsWorksWithAot()
    {
        var assembly = typeof(CoreAotCompatibilityTests).Assembly;

        // This uses reflection but should be AOT-safe with proper attributes
        var targetFramework = assembly.GetTargetFrameworkName();

        if (targetFramework is null)
        {
            return;
        }

        await Assert.That(targetFramework).Contains("net");
    }

    /// <summary>Test that multiple service registration works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task MultipleServiceRegistrationWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        resolver.Register<ITestInterface>(static () => new TestImplementation());
        resolver.Register<ITestInterface>(static () => new AlternateTestImplementation());

        var services = resolver.GetServices<ITestInterface>().ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services).Count().IsEqualTo(ExpectedTwoRegistrations);
            await Assert.That(services).Any(static s => s is TestImplementation);
            await Assert.That(services).Any(static s => s is AlternateTestImplementation);
        }
    }

    /// <summary>Test that locator static methods work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LocatorStaticWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());

        using var resolveInner = resolver.WithResolver();
        var logger = AppLocator.Current.GetService<ILogger>();

        using (Assert.Multiple())
        {
            await Assert.That(logger).IsNotNull();
            await Assert.That(logger).IsTypeOf<DebugLogger>();
        }
    }

    /// <summary>
    /// Test that generic type registration with constraints works with AOT.
    /// This tests DynamicallyAccessedMembers annotations on generic type parameters.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GenericTypeRegistrationWithConstraintsWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        // Register types with new() constraint
        resolver.Register<ITestInterface, TestImplementation>();
        resolver.Register<IEnableLogger, TestService>();

        var testInterface = resolver.GetService<ITestInterface>();
        var enableLogger = resolver.GetService<IEnableLogger>();

        using (Assert.Multiple())
        {
            await Assert.That(testInterface).IsTypeOf<TestImplementation>();
            await Assert.That(enableLogger).IsTypeOf<TestService>();
        }
    }

    /// <summary>Test that service registrations with contracts work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ContractBasedRegistrationWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        const string contract1 = "Contract1";
        const string contract2 = "Contract2";

        resolver.RegisterConstant<ITestInterface>(new TestImplementation(), contract1);
        resolver.RegisterConstant<ITestInterface>(new AlternateTestImplementation(), contract2);
        resolver.RegisterConstant<ITestInterface>(new TestImplementation()); // Default

        var service1 = resolver.GetService<ITestInterface>(contract1);
        var service2 = resolver.GetService<ITestInterface>(contract2);
        var defaultService = resolver.GetService<ITestInterface>();

        using (Assert.Multiple())
        {
            await Assert.That(service1).IsTypeOf<TestImplementation>();
            await Assert.That(service2).IsTypeOf<AlternateTestImplementation>();
            await Assert.That(defaultService).IsTypeOf<TestImplementation>();
        }
    }

    /// <summary>Test that type-based service queries work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TypeBasedServiceQueriesWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant(new DebugLogger(), typeof(ILogger));
        resolver.RegisterConstant(new DefaultLogManager(resolver), typeof(ILogManager));
        var logger = resolver.GetService(TestType.Erase(typeof(ILogger)));
        var logManager = resolver.GetService(TestType.Erase(typeof(ILogManager)));
        var services = resolver.GetServices(TestType.Erase(typeof(ILogger))).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(logger).IsTypeOf<DebugLogger>();
            await Assert.That(logManager).IsTypeOf<DefaultLogManager>();
            await Assert.That(services).Count().IsEqualTo(1);
        }
    }

    /// <summary>Test that HasRegistration queries work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationQueriesWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        // Before registration
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsFalse();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), Contract)).IsFalse();
        }

        // After registration
        resolver.RegisterConstant<ITestInterface>(new TestImplementation());
        resolver.RegisterConstant<ITestInterface>(new AlternateTestImplementation(), Contract);

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), Contract)).IsTrue();
        }
    }

    /// <summary>Test that comprehensive logging functionality works with AOT. This tests generic logging methods with type parameters.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ComprehensiveLoggingWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());
        resolver.RegisterConstant<ILogManager>(new DefaultLogManager(resolver));
        using var resolverInner = resolver.WithResolver();
        var logger = resolver.GetService<ILogManager>()?.GetLogger<CoreAotCompatibilityTests>();
        await Assert.That(logger).IsNotNull();

        // Generic logging methods + culture + exceptions shouldn't throw
        await Assert.That(() =>
        {
            RequiredValue.Of(logger).Debug<string>("Debug with generic type");
            logger.Info<int>("Info with generic type");
            logger.Warn<CoreAotCompatibilityTests>("Warn with generic type");
            logger.Error<ITestInterface>("Error with generic type");
            logger.Fatal<TestImplementation>("Fatal with generic type");

            logger.Debug(CultureInfo.InvariantCulture, "Debug with culture: {0}", "test");
            logger.Info(CultureInfo.InvariantCulture, "Info with culture: {0}", "test");
            logger.Warn(CultureInfo.InvariantCulture, "Warn with culture: {0}", "test");
            logger.Error(CultureInfo.InvariantCulture, "Error with culture: {0}", "test");
            logger.Fatal(CultureInfo.InvariantCulture, "Fatal with culture: {0}", "test");

            var testException = new InvalidOperationException("Test exception");
            logger.Debug(testException, "Debug with exception");
            logger.Info(testException, "Info with exception");
            logger.Warn(testException, "Warn with exception");
            logger.Error(testException, "Error with exception");
            logger.Fatal(testException, "Fatal with exception");
        }).ThrowsNothing();
    }

    /// <summary>
    /// Test that allocation-free logging methods work with AOT.
    /// This ensures that high-performance logging scenarios are AOT-compatible.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AllocationFreeLoggingWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());
        resolver.RegisterConstant<ILogManager>(new DefaultLogManager(resolver));
        using var resolverInner = resolver.WithResolver();
        var logger = resolver.GetService<ILogManager>()?.GetLogger<CoreAotCompatibilityTests>();
        await Assert.That(logger).IsNotNull();

        await Assert.That(() =>
        {
            RequiredValue.Of(logger).Debug(CultureInfo.InvariantCulture, SimpleMessageFormat, "arg1");
            logger.Debug(CultureInfo.InvariantCulture, TwoArgsFormat, "arg1", "arg2");
            logger.Debug(CultureInfo.InvariantCulture, ThreeArgsFormat, "arg1", "arg2", "arg3");

            logger.Info(CultureInfo.InvariantCulture, SimpleMessageFormat, "arg1");
            logger.Info(CultureInfo.InvariantCulture, TwoArgsFormat, "arg1", "arg2");
            logger.Info(CultureInfo.InvariantCulture, ThreeArgsFormat, "arg1", "arg2", "arg3");

            logger.Warn(CultureInfo.InvariantCulture, SimpleMessageFormat, "arg1");
            logger.Warn(CultureInfo.InvariantCulture, TwoArgsFormat, "arg1", "arg2");
            logger.Warn(CultureInfo.InvariantCulture, ThreeArgsFormat, "arg1", "arg2", "arg3");

            logger.Error(CultureInfo.InvariantCulture, SimpleMessageFormat, "arg1");
            logger.Error(CultureInfo.InvariantCulture, TwoArgsFormat, "arg1", "arg2");
            logger.Error(CultureInfo.InvariantCulture, ThreeArgsFormat, "arg1", "arg2", "arg3");

            // Higher-arity
            logger.Debug(CultureInfo.InvariantCulture, "Four args: {0} {1} {2} {3}", "arg1", "arg2", "arg3", "arg4");
            logger.Debug(CultureInfo.InvariantCulture, "Five args: {0} {1} {2} {3} {4}", "arg1", "arg2", "arg3", "arg4", "arg5");
        }).ThrowsNothing();
    }

    /// <summary>Test that static logging host works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task StaticLoggingHostWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());
        resolver.RegisterConstant<ILogManager>(new DefaultLogManager(resolver));
        using var resolvedInner = resolver.WithResolver();

        await Assert.That(static () =>
        {
            LogHost.Default.Debug("Static debug message");
            LogHost.Default.Info("Static info message");
            LogHost.Default.Warn("Static warn message");
            LogHost.Default.Error("Static error message");
            LogHost.Default.Fatal("Static fatal message");
            LogHost.Default.Debug("Static debug with param: {0}");
        }).ThrowsNothing();
    }

    /// <summary>Test that WrappingFullLogger works correctly with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WrappingFullLoggerWorksWithAot()
    {
        var baseLogger = new DebugLogger();
        var wrappingLogger = new WrappingFullLogger(baseLogger);

        await Assert.That(() =>
        {
            wrappingLogger.Debug("Debug message");
            wrappingLogger.Info("Info message");
            wrappingLogger.Warn("Warn message");
            wrappingLogger.Error("Error message");
            wrappingLogger.Fatal("Fatal message");

            // Generic types
            wrappingLogger.Debug<string>("Generic debug");
            wrappingLogger.Info<int>("Generic info");
            wrappingLogger.Warn<CoreAotCompatibilityTests>("Generic warn");

            // Exceptions
            var exception = new InvalidOperationException("Test exception");
            wrappingLogger.Debug(exception, "Debug with exception");
            wrappingLogger.Info(exception, "Info with exception");
            wrappingLogger.Error(exception, "Error with exception");

            // Formatting
            wrappingLogger.Debug(CultureInfo.InvariantCulture, "Formatted message: {0}", "test");
            wrappingLogger.Info(CultureInfo.InvariantCulture, "Multiple params: {0} {1}", "test1", "test2");
        }).ThrowsNothing();
    }

    /// <summary>Test that platform mode detector works with AOT including design mode detection.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PlatformModeDetectorWorksWithAot()
    {
        var defaultDetector = new DefaultModeDetector();
        var platformDetector = new DefaultPlatformModeDetector();

        var inUnitTest1 = defaultDetector.InUnitTestRunner();
        var inDesignMode = platformDetector.InDesignMode();
        using (Assert.Multiple())
        {
            await Assert.That(inUnitTest1).IsNotNull();
            await Assert.That(RequiredValue.Of(inUnitTest1)).IsTrue();

            // We're not in design mode during tests
            await Assert.That(inDesignMode).IsNotNull();
            await Assert.That(RequiredValue.Of(inDesignMode)).IsFalse();
        }
    }

    /// <summary>Test that service registration callbacks with different parameters work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbacksWithContractsWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        var defaultCallbackTriggered = false;
        var contractCallbackTriggered = false;
        const string contract = "TestContract";

        using var defaultSubscription = resolver.ServiceRegistrationCallback(
            typeof(ITestInterface),
            null,
            _ => defaultCallbackTriggered = true);

        using var contractSubscription = resolver.ServiceRegistrationCallback(
            TestType.Erase(typeof(ITestInterface)),
            contract,
            _ => contractCallbackTriggered = true);

        resolver.RegisterConstant<ITestInterface>(new TestImplementation());
        resolver.RegisterConstant<ITestInterface>(new AlternateTestImplementation(), contract);

        using (Assert.Multiple())
        {
            await Assert.That(defaultCallbackTriggered).IsTrue();
            await Assert.That(contractCallbackTriggered).IsTrue();
        }
    }

    /// <summary>Test that service unregistration scenarios work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ComprehensiveServiceUnregistrationWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        const string contract = "TestContract";

        // Register multiple services
        resolver.RegisterConstant<ITestInterface>(new TestImplementation());
        resolver.RegisterConstant<ITestInterface>(new AlternateTestImplementation(), contract);
        resolver.Register<ITestInterface>(static () => new TestImplementation(), FactoryContract);

        // Verify initial registrations
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), contract)).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), FactoryContract)).IsTrue();
        }

        // Unregister current (default contract)
        resolver.UnregisterCurrent<ITestInterface>();
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsFalse();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), contract)).IsTrue();
        }

        // Unregister current with contract
        resolver.UnregisterCurrent<ITestInterface>(contract);
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), contract)).IsFalse();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), FactoryContract)).IsTrue();
        }

        // Unregister all (default contract only)
        resolver.RegisterConstant<ITestInterface>(new TestImplementation());
        resolver.Register<ITestInterface>(static () => new AlternateTestImplementation());
        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsTrue();

        resolver.UnregisterAll<ITestInterface>();
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsFalse();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)), FactoryContract)).IsTrue();
        }
    }

    /// <summary>Test that fluent registration APIs work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FluentRegistrationApisWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        resolver.RegisterAnd<ITestInterface>(static () => new TestImplementation())
                .RegisterConstantAnd<ILogger>(new DebugLogger())
                .RegisterLazySingletonAnd<ILogManager>(() => new DefaultLogManager(resolver))
                .Register<IEnableLogger>(static () => new TestService());

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ILogger)))).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ILogManager)))).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(IEnableLogger)))).IsTrue();
        }

        var testInterface = resolver.GetService<ITestInterface>();
        var logger = resolver.GetService<ILogger>();
        var logManager = resolver.GetService<ILogManager>();
        var enableLogger = resolver.GetService<IEnableLogger>();

        using (Assert.Multiple())
        {
            await Assert.That(testInterface).IsNotNull();
            await Assert.That(logger).IsNotNull();
            await Assert.That(logManager).IsNotNull();
            await Assert.That(enableLogger).IsNotNull();
        }
    }

    /// <summary>Test that resolver scoping and isolation work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResolverScopingWorksWithAot()
    {
        using var originalResolver = new InstanceGenericFirstDependencyResolver();
        originalResolver.RegisterConstant<ILogger>(new DebugLogger());

        // Set as current resolver
        using var originalScope = originalResolver.WithResolver();

        // Create a scoped resolver with a different logger
        using var scopedResolver = new InstanceGenericFirstDependencyResolver();
        scopedResolver.RegisterConstant<ILogger>(new ConsoleLogger());

        using (scopedResolver.WithResolver())
        {
            var logger = Locator.Current.GetService<ILogger>();
            using (Assert.Multiple())
            {
                await Assert.That(logger).IsNotNull();
                await Assert.That(logger).IsTypeOf<ConsoleLogger>();
            }
        }

        // After exiting the scoped resolver, we should be back to the original resolver
        var revertedLogger = Locator.Current.GetService<ILogger>();
        if (revertedLogger is null)
        {
            return;
        }

        await Assert.That(revertedLogger).IsNotTypeOf<ConsoleLogger>();
    }

    /// <summary>Test that callback suppression works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CallbackSuppressionWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        var resolverCallbackTriggered = false;
        var serviceCallbackTriggered = false;

        // Register resolver change callback (called immediately once)
        using var resolverSubscription = Locator.RegisterResolverCallbackChanged(() => resolverCallbackTriggered = true);
        resolverCallbackTriggered = false; // clear immediate-call effect

        // Register service registration callback
        using var serviceSubscription = resolver.ServiceRegistrationCallback(
            typeof(ILogger),
            null,
            _ => serviceCallbackTriggered = true);

        // Suppressed resolver callback
        using (resolver.WithResolver(suppressResolverCallback: true))
        {
            resolver.RegisterConstant<ILogger>(new DebugLogger());
        }

        using (Assert.Multiple())
        {
            await Assert.That(serviceCallbackTriggered).IsTrue();
            await Assert.That(resolverCallbackTriggered).IsFalse();
        }

        // Reset
        resolverCallbackTriggered = false;
        serviceCallbackTriggered = false;

        // Without suppression
        using (resolver.WithResolver(suppressResolverCallback: false))
        {
            resolver.RegisterConstant<ILogger>(new ConsoleLogger());
        }

        using (Assert.Multiple())
        {
            await Assert.That(serviceCallbackTriggered).IsTrue();
            await Assert.That(resolverCallbackTriggered).IsTrue();
        }
    }

    /// <summary>Test that cross-casting and type conversions work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TypeConversionsWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        var service = new TestServiceWithMultipleInterfaces();
        resolver.RegisterConstant<ITestInterface>(service);
        resolver.RegisterConstant<IEnableLogger>(service);

        var testInterface = resolver.GetService<ITestInterface>();
        var enableLogger = resolver.GetService<IEnableLogger>();

        using (Assert.Multiple())
        {
            await Assert.That(testInterface).IsNotNull();
            await Assert.That(enableLogger).IsNotNull();
            await Assert.That(testInterface).IsSameReferenceAs(service);
            await Assert.That(enableLogger).IsSameReferenceAs(service);
        }
    }

    /// <summary>Test that complex nested generic scenarios work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NestedGenericScenariosWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        resolver.Register<IEnumerable<ITestInterface>>(static () => new List<ITestInterface> { new TestImplementation(), new AlternateTestImplementation() });

        resolver.Register<Func<ITestInterface>>(static () => static () => new TestImplementation());
        resolver.Register(static () => new Lazy<ILogger>(static () => new DebugLogger()));

        var enumerable = resolver.GetService<IEnumerable<ITestInterface>>();
        var factory = resolver.GetService<Func<ITestInterface>>();
        var lazy = resolver.GetService<Lazy<ILogger>>();

        using (Assert.Multiple())
        {
            await Assert.That(enumerable).IsNotNull();
            await Assert.That(RequiredValue.Of(factory)).IsNotNull();
            await Assert.That(lazy).IsNotNull();
            await Assert.That(RequiredValue.Of(enumerable).Count()).IsEqualTo(ExpectedTwoRegistrations);
            await Assert.That(factory()).IsNotNull();
            await Assert.That(RequiredValue.Of(lazy).Value).IsTypeOf<DebugLogger>();
        }
    }

    /// <summary>Tests concurrent access scenarios with AOT compatibility.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ConcurrentAccessWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterLazySingleton<ILogger>(static () => new DebugLogger());

        var exceptions = new List<Exception>();
        const int taskCount = 10;
        var tasks = new Task[taskCount];

        for (var i = 0; i < taskCount; i++)
        {
            tasks[i] = Task.Run(async () =>
            {
                try
                {
                    for (var j = 0; j < ConcurrentIterationsPerTask; j++)
                    {
                        var logger = resolver.GetService<ILogger>();
                        await Assert.That(logger).IsNotNull();

                        var services = resolver.GetServices<ILogger>();
                        await Assert.That(services).IsNotNull();

                        var hasRegistration = resolver.HasRegistration(TestType.Erase(typeof(ILogger)));
                        await Assert.That(hasRegistration).IsTrue();
                    }
                }
                catch (Exception ex)
                {
                    lock (_exceptionsLock)
                    {
                        exceptions.Add(ex);
                    }
                }
            });
        }

        await Task.WhenAll(tasks);

        await Assert.That(exceptions).IsEmpty();
    }

    /// <summary>Test that null service type handling works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NullServiceTypeHandlingWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        var nullService = resolver.GetService(null);
        var nullServices = resolver.GetServices(null);

        using (Assert.Multiple())
        {
            await Assert.That(nullService).IsNull();
            await Assert.That(nullServices).IsNotNull();
            await Assert.That(resolver.HasRegistration(null)).IsFalse();
        }
    }

    /// <summary>Test that dependency resolver extension methods work with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DependencyResolverExtensionsWorksWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsFalse();

        resolver.RegisterConstant<ITestInterface>(new TestImplementation());
        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ITestInterface)))).IsTrue();

        var service = resolver.GetService<ITestInterface>();
        var services = resolver.GetServices<ITestInterface>();

        using (Assert.Multiple())
        {
            await Assert.That(service).IsTypeOf<TestImplementation>();
            await Assert.That(services).IsNotNull();
            await Assert.That(services.Count()).IsEqualTo(1);
        }
    }

    /// <summary>Test that dependency injection with parameterized constructors works with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ParameterizedConstructorsWorkWithAot()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ILogger>(new DebugLogger());

        resolver.Register<ITestInterface>(() => new TestImplementationWithDependency(RequiredValue.Of(resolver.GetService<ILogger>())));

        var service = resolver.GetService<ITestInterface>();

        using (Assert.Multiple())
        {
            await Assert.That(service).IsTypeOf<TestImplementationWithDependency>();
            if (service is TestImplementationWithDependency typed)
            {
                await Assert.That(typed.Logger).IsTypeOf<DebugLogger>();
            }
        }
    }

    /// <summary>Test that service disposal works correctly with AOT.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceDisposalWorksWithAot()
    {
        var disposableService = new DisposableTestService();
        var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant<ITestInterface>(disposableService);

        resolver.Dispose();

        await Assert.That(disposableService.IsDisposed).IsTrue();
    }

    /// <summary>Verifies that a resolved lazy singleton is disposed with its resolver.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LazySingletonDisposalWorksWithAot()
    {
        var disposableService = new DisposableTestService();
        using (var resolver = new InstanceGenericFirstDependencyResolver())
        {
            resolver.RegisterLazySingleton<ITestInterface>(() => disposableService);

            await Assert.That(resolver.GetService<ITestInterface>()).IsSameReferenceAs(disposableService);
        }

        await Assert.That(disposableService.IsDisposed).IsTrue();
    }

    /// <summary>Basic test implementation of <see cref="ITestInterface"/>.</summary>
    private sealed class TestImplementation : ITestInterface
    {
        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetValue() => "Test Implementation";
    }

    /// <summary>Alternate test implementation of <see cref="ITestInterface"/> used for contract resolution tests.</summary>
    private sealed class AlternateTestImplementation : ITestInterface
    {
        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetValue() => "Alternate Test Implementation";
    }

    /// <summary>Test implementation of <see cref="ITestInterface"/> that takes a constructor dependency.</summary>
    /// <param name="logger">The logger to inject.</param>
    private sealed class TestImplementationWithDependency(ILogger logger) : ITestInterface
    {
        /// <summary>Gets the injected logger.</summary>
        public ILogger Logger { get; } = logger;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetValue() => "Test Implementation With Dependency";
    }

    /// <summary>Test implementation of <see cref="ITestInterface"/> that tracks disposal.</summary>
    private sealed class DisposableTestService : ITestInterface, IDisposable
    {
        /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetValue() => "Disposable Test Service";

        /// <inheritdoc />
        public void Dispose() => IsDisposed = true;
    }

    /// <summary>Simple test service that implements IEnableLogger for testing purposes.</summary>
    private sealed class TestService : IEnableLogger
    {
        /// <summary>Gets or sets the logger associated with this service.</summary>
        public IFullLogger? Logger { get; set; }
    }

    /// <summary>Test service that implements multiple interfaces for cross-casting tests.</summary>
    private sealed class TestServiceWithMultipleInterfaces : ITestInterface, IEnableLogger
    {
        /// <summary>Gets or sets the logger associated with this service.</summary>
        public IFullLogger? Logger { get; set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetValue() => "Multi-Interface Service";
    }
}
