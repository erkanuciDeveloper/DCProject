using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Application.Features.Users.Commands.UpdateUser
{
    /// <summary>
    /// Update user command
    /// </summary>
    public class UpdateUserCommand :IRequest<Unit>
    {
        public Guid Id {get ; set;}

        public string UserName {get ; set;} = string.Empty;

        public string UserSurname {get ; set;} = string.Empty;

        public string UserEmail {get ; set;} = string.Empty;

        public string UserPassword {get ; set;} = string.Empty;

        public UpdateUserCommand(Guid id, string userName, string userSurname, string userEmail, string userPassword)
        {
            Id = id;
            UserName = userName;
            UserSurname = userSurname;
            UserEmail = userEmail;
            UserPassword = userPassword;
        }

        public UpdateUserCommand()
        {
    
        }
    }
}
