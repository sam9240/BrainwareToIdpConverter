namespace SCBCdrPROJLib
{
    /// <summary>
    /// Enum representing load modes for Brainware SDP project files
    /// In production, this comes from the Brainware COM library (SCBCdrPROJLib)
    /// This is a stub implementation for development/testing purposes
    /// </summary>
    public enum CdrLoadMode
    {
        /// <summary>
        /// Load project in read-only mode
        /// </summary>
        CdrLoadModeReadOnly = 0,

        /// <summary>
        /// Load project in read-write mode
        /// </summary>
        CdrLoadModeReadWrite = 1
    }
}
