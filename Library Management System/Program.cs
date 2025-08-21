// See https://aka.ms/new-console-template for more information
using Library_Management_System.controller;


try
{
    Controller.RunProgram();
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
    Controller.RunProgram();
}
