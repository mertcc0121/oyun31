using System.Runtime.CompilerServices;

// Test assembly'leri runtime koddaki internal üyeleri görebilsin.
[assembly: InternalsVisibleTo("LastLantern.Tests.EditMode")]
[assembly: InternalsVisibleTo("LastLantern.Tests.PlayMode")]
