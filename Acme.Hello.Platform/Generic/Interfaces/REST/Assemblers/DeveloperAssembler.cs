using Acme.Hello.Platform.Generic.Interfaces.REST.Resources;
using Acme.Hello.Platform.Generic.Domain.Model.Entities;
namespace Acme.Hello.Platform.Generic.Interfaces.REST.Assemblers;
/// <summary>
/// Assembler for developer entity, responsible for converting between.
///request to entity.
/// </summary>

public static class DeveloperAssembler
{
    /// <summary>
    /// Converts a <see cref="GreetDeveloperRequest"/> request to an <see cref="Developer"/> entity.
    /// 
    /// </summary>
    /// <param name="request">the <see cref="GreetDeveloperRequest"/> request containing the</param>
    /// <returns>An Instance of <see cref="Developer/> </returns>
    
    public static Developer? ToEntityFromRequest(GreetDeveloperRequest? request)
    {
        if (request is null
            || string.IsNullOrWhiteSpace(request.FirstName)
            || string.IsNullOrWhiteSpace(request.LastName))
            return null;
        
        return new Developer(request.FirstName, request.LastName);
    }
}