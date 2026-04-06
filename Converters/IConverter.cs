using SCBCdrPROJLib;
using BrainwareToIdpConverter.Models;

namespace BrainwareToIdpConverter.Converters
{
    public interface IConverter
    {
        /// <summary>
        /// Convert SDP project data into IDP configuration
        /// </summary>
        /// <param name="sdpProject">Loaded SDP project</param>
        /// <param name="idpConfig">IDP config to populate</param>
        /// <param name="projectName">Project name for ID generation</param>
        void Convert(SCBCdrProject sdpProject, IdpConfig idpConfig, string projectName);
    }
}
