using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;

namespace SIARAWEB.Tests
{
    public class Program
    {
        public static async Task<int> Main(string[] args)
        {
            Console.WriteLine("================================================================================");
            Console.WriteLine("                  SIARAWEB Unit & Integration Test Suite                        ");
            Console.WriteLine("================================================================================");

            var stopwatch = Stopwatch.StartNew();
            var testClasses = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.GetMethods().Any(m =>
                    m.GetCustomAttribute<FactAttribute>() != null ||
                    m.GetCustomAttribute<TheoryAttribute>() != null))
                .OrderBy(t => t.Name)
                .ToList();

            int totalTests = 0;
            int totalPassed = 0;
            int totalFailed = 0;
            var failureDetails = new List<(string Suite, string TestName, string Message, string? StackTrace)>();

            foreach (var testClass in testClasses)
            {
                Console.WriteLine($"\n▶ Test Suite: {testClass.Name}");
                int suitePassed = 0;
                int suiteFailed = 0;

                var testMethods = testClass.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Where(m => m.GetCustomAttribute<FactAttribute>() != null || m.GetCustomAttribute<TheoryAttribute>() != null)
                    .OrderBy(m => m.Name)
                    .ToList();

                foreach (var method in testMethods)
                {
                    var factAttr = method.GetCustomAttribute<FactAttribute>();
                    var theoryAttr = method.GetCustomAttribute<TheoryAttribute>();
                    var inlineDataAttrs = method.GetCustomAttributes<InlineDataAttribute>().ToList();

                    var invocations = new List<object?[]>();
                    if (theoryAttr != null && inlineDataAttrs.Any())
                    {
                        foreach (var data in inlineDataAttrs)
                        {
                            invocations.Add(data.GetData(method).FirstOrDefault() ?? Array.Empty<object?>());
                        }
                    }
                    else
                    {
                        invocations.Add(Array.Empty<object?>());
                    }

                    foreach (var parameters in invocations)
                    {
                        totalTests++;
                        string displayName = method.Name;
                        if (parameters.Length > 0)
                        {
                            displayName += $"({string.Join(", ", parameters.Select(p => p == null ? "null" : p.ToString()))})";
                        }

                        object? instance = null;
                        try
                        {
                            instance = Activator.CreateInstance(testClass);
                            var result = method.Invoke(instance, parameters.Length > 0 ? parameters : null);
                            if (result is Task task)
                            {
                                await task;
                            }

                            suitePassed++;
                            totalPassed++;
                            Console.WriteLine($"  ✔ PASS: {displayName}");
                        }
                        catch (Exception ex)
                        {
                            suiteFailed++;
                            totalFailed++;
                            var inner = ex is TargetInvocationException tie ? tie.InnerException ?? ex : ex;
                            failureDetails.Add((testClass.Name, displayName, inner.Message, inner.StackTrace));
                            Console.WriteLine($"  ✖ FAIL: {displayName} -> {inner.Message}");
                        }
                        finally
                        {
                            if (instance is IDisposable disposable)
                            {
                                disposable.Dispose();
                            }
                            else if (instance is IAsyncDisposable asyncDisposable)
                            {
                                await asyncDisposable.DisposeAsync();
                            }
                        }
                    }
                }

                Console.WriteLine($"  Subtotal {testClass.Name}: {suitePassed} passed, {suiteFailed} failed.");
            }

            stopwatch.Stop();

            Console.WriteLine("\n================================================================================");
            Console.WriteLine("                             EXECUTION SUMMARY                                  ");
            Console.WriteLine("================================================================================");
            Console.WriteLine($"Total Tests Executed : {totalTests}");
            Console.WriteLine($"Passed               : {totalPassed}");
            Console.WriteLine($"Failed               : {totalFailed}");
            Console.WriteLine($"Total Time           : {stopwatch.ElapsedMilliseconds} ms");

            if (totalFailed > 0)
            {
                Console.WriteLine("\nFailures Detail:");
                foreach (var (suite, test, message, trace) in failureDetails)
                {
                    Console.WriteLine($"\n[FAIL] {suite}.{test}");
                    Console.WriteLine($"Error: {message}");
                    Console.WriteLine(trace);
                }
            }

            Console.WriteLine("================================================================================\n");

            return totalFailed == 0 ? 0 : 1;
        }
    }
}
