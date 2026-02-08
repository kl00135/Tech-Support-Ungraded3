using TechSupport.DBAccess;

namespace TechSupport.Controller
{
    /// <summary>
    /// Controls login authentication logic.
    /// </summary>
    public class LoginController
    {
        private readonly LoginDBDAL _loginDal;

        public LoginController(string connectionString)
        {
            _loginDal = new LoginDBDAL(connectionString);
        }

        /// <summary>
        /// Authenticates user credentials.
        /// </summary>
        public bool Authenticate(string username, string password)
        {
            return _loginDal.Authenticate(username, password);
        }
    }
}
