using NeuralNetworkDemo.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeuralNetworkDemo.Chapters;

public static class Chapter1
{
    internal static void Run()
    {


        (double, double) values = GetValues();


        // The homebody: Alice counts 1, Bob counts 1, and the mood is -1.5
        var homebody = new Neuron([1, 1], bias: -1.5, Activation.Step);

        // Same alogrithm, and bias. user chooses Alice and Bob
       var userbody = new Neuron([values.Item1, values.Item2], bias: -1.5, Activation.Step);


        Party.Show((alice, bob) => homebody.Forward(alice, bob));
        Party.Show((alice, bob) =>  userbody.Forward(alice, bob));

        Console.WriteLine(homebody);
        Console.WriteLine(userbody);
    }

    private static (double, double) GetValues()
    {
        double dAlice, dBob;

        Console.WriteLine("Enter bool value for Alice");
        string? sAlice = Console.ReadLine();

        Console.WriteLine("Enter bool value foor Bob");
        string? sBob = Console.ReadLine();

        double.TryParse(sAlice, out dAlice);
        double.TryParse(sBob, out dBob);
        return (dAlice, dBob);
    }
}
