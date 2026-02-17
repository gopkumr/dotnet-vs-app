namespace DotnetVS.SharedKernel.Abstractions;

public interface ICommand
{
}

public interface ICommand<out TResult> : ICommand
{
}
