using System.Configuration;
using System.Data.SqlClient;

namespace WcfServiceBlogApp.Infrastructure.Sql
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            EnsureDatabaseExists();
            using (var conn = DbConnectionFactory.Create())
            {
                conn.Open();
                EnsureSchema(conn);
                SeedIfEmpty(conn);
            }
        }

        private static void EnsureDatabaseExists()
        {
            var builder = new SqlConnectionStringBuilder(
                ConfigurationManager.ConnectionStrings["BlogDb"].ConnectionString);

            var dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var conn = new SqlConnection(builder.ConnectionString))
            using (var cmd = new SqlCommand(
                $"IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'{dbName}') CREATE DATABASE [{dbName}]",
                conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void EnsureSchema(SqlConnection conn)
        {
            const string sql = @"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Authors')
    CREATE TABLE Authors (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(100)  NOT NULL,
        LastName  NVARCHAR(100)  NOT NULL,
        Email     NVARCHAR(200)  NOT NULL UNIQUE,
        Bio       NVARCHAR(1000) NULL,
        JoinedAt  DATETIME2      NOT NULL DEFAULT GETUTCDATE()
    );

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Categories')
    CREATE TABLE Categories (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        Slug        NVARCHAR(100) NOT NULL UNIQUE
    );

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Articles')
    CREATE TABLE Articles (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Title       NVARCHAR(300)  NOT NULL,
        Summary     NVARCHAR(1000) NULL,
        Content     NVARCHAR(MAX)  NULL,
        AuthorId    INT            NOT NULL REFERENCES Authors(Id),
        CategoryId  INT            NOT NULL REFERENCES Categories(Id),
        PublishedAt DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2      NULL,
        IsPublished BIT            NOT NULL DEFAULT 0
    );

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Comments')
    CREATE TABLE Comments (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        ArticleId   INT            NOT NULL REFERENCES Articles(Id),
        AuthorName  NVARCHAR(100)  NULL,
        AuthorEmail NVARCHAR(200)  NULL,
        Content     NVARCHAR(2000) NOT NULL,
        PostedAt    DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        IsApproved  BIT            NOT NULL DEFAULT 0
    );";

            using (var cmd = new SqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static void SeedIfEmpty(SqlConnection conn)
        {
            using (var check = new SqlCommand("SELECT COUNT(1) FROM Authors", conn))
                if ((int)check.ExecuteScalar() > 0) return;

            SeedAuthors(conn);
            SeedCategories(conn);
            SeedArticles(conn);
            SeedComments(conn);
        }

        private static void SeedAuthors(SqlConnection conn)
        {
            const string sql = @"
INSERT INTO Authors (FirstName, LastName, Email, Bio, JoinedAt) VALUES
(N'Alice',  N'Johnson', N'alice@blogapp.com',
 N'Senior .NET engineer with 10 years of enterprise development experience. Specialises in service-oriented architecture and WCF.',
 DATEADD(YEAR, -3, GETUTCDATE())),
(N'Bob',    N'Smith',   N'bob@blogapp.com',
 N'Software architect focused on distributed systems, microservices and clean design principles.',
 DATEADD(YEAR, -2, GETUTCDATE())),
(N'Carol',  N'Williams',N'carol@blogapp.com',
 N'Full-stack developer and technical writer. Passionate about making complex topics approachable for every developer.',
 DATEADD(MONTH, -18, GETUTCDATE())),
(N'David',  N'Brown',   N'david@blogapp.com',
 N'DevOps engineer specialising in CI/CD pipelines, containerisation and cloud infrastructure on Azure.',
 DATEADD(MONTH, -12, GETUTCDATE())),
(N'Emma',   N'Davis',   N'emma@blogapp.com',
 N'Frontend developer and UX enthusiast. Writes about modern JavaScript, CSS architecture and web performance.',
 DATEADD(MONTH, -6, GETUTCDATE()));";

            using (var cmd = new SqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static void SeedCategories(SqlConnection conn)
        {
            const string sql = @"
INSERT INTO Categories (Name, Description, Slug) VALUES
(N'Technology',     N'Articles covering software development, tools and emerging technologies.',          N'technology'),
(N'Architecture',   N'Software design patterns, architectural styles and system design best practices.',  N'architecture'),
(N'Tutorials',      N'Step-by-step guides that walk you through building real-world solutions.',          N'tutorials'),
(N'News',           N'Roundups and commentary on the latest happenings in the software industry.',        N'news'),
(N'Opinion',        N'Perspectives and debates on trends, tools and practices shaping modern software.',  N'opinion'),
(N'Best Practices', N'Battle-tested techniques and recommendations every professional developer should know.', N'best-practices');";

            using (var cmd = new SqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static void SeedArticles(SqlConnection conn)
        {
            const string sql = @"
-- Technology (CategoryId = 1)
INSERT INTO Articles (Title, Summary, Content, AuthorId, CategoryId, PublishedAt, IsPublished) VALUES
(N'Getting Started with WCF',
 N'A practical introduction to Windows Communication Foundation for .NET developers.',
 N'Windows Communication Foundation (WCF) is Microsoft''s unified programming model for building service-oriented applications. It supports multiple transport protocols, message encodings, and security models under a single API. In this article we walk through creating your first WCF service, defining a service contract with [ServiceContract] and [OperationContract], and hosting it in IIS using basicHttpBinding for maximum interoperability.',
 1, 1, DATEADD(DAY, -60, GETUTCDATE()), 1),

(N'Understanding SOAP Envelopes and WSDL',
 N'Deep-dive into the SOAP message format and how WSDL describes your service to consumers.',
 N'Every SOAP message is wrapped in an XML envelope consisting of an optional Header and a required Body element. The Header carries cross-cutting concerns such as authentication tokens and correlation IDs, while the Body carries the actual operation payload. WSDL (Web Services Description Language) is the machine-readable contract that describes every message, binding, and port your service exposes. Understanding WSDL is essential for generating accurate client proxies with svcutil or Add Service Reference.',
 1, 1, DATEADD(DAY, -45, GETUTCDATE()), 1),

(N'Securing WCF Services with Transport and Message Security',
 N'How to choose between transport-level and message-level security for your WCF endpoints.',
 N'WCF offers two primary security modes. Transport security (e.g. HTTPS) encrypts the channel but only protects the message in transit. Message security embeds encryption and signatures directly inside the SOAP envelope, providing end-to-end protection even across intermediaries. For intranet scenarios, Windows authentication over net.tcp with transport security is often the simplest choice. For internet-facing services, consider message security with certificates or federated identity via WS-Federation.',
 2, 1, DATEADD(DAY, -30, GETUTCDATE()), 1),

-- Architecture (CategoryId = 2)
(N'Clean Architecture in .NET Applications',
 N'How to apply clean architecture principles to structure your .NET codebase for long-term maintainability.',
 N'Clean architecture, popularised by Robert C. Martin, organises code into concentric rings: Entities, Use Cases, Interface Adapters, and Frameworks. Dependencies always point inward; the domain layer knows nothing about databases, HTTP, or WCF. In a .NET context this maps naturally to separate class libraries: Domain (entities + repository interfaces), Application (service interfaces + DTOs), Infrastructure (EF/ADO.NET repositories), and Presentation (WCF services, Web API controllers).',
 2, 2, DATEADD(DAY, -50, GETUTCDATE()), 1),

(N'Repository Pattern and Unit of Work in ADO.NET',
 N'Implementing the repository and unit-of-work patterns without an ORM.',
 N'The repository pattern abstracts data access behind an interface, making business logic testable without a real database. When using raw ADO.NET, each repository method opens a SqlConnection, executes a command, and maps the SqlDataReader to domain entities. The unit-of-work pattern groups multiple repository operations under a single SqlTransaction, ensuring atomicity. This article demonstrates both patterns implemented against SQL Server LocalDB with no ORM dependency.',
 3, 2, DATEADD(DAY, -35, GETUTCDATE()), 1),

(N'CQRS and Event Sourcing: When and Why',
 N'An honest look at when CQRS and event sourcing add value versus add complexity.',
 N'Command Query Responsibility Segregation (CQRS) separates write models from read models, allowing each to be optimised independently. Combined with event sourcing — persisting state as a sequence of immutable events rather than current values — it enables powerful audit trails and temporal queries. However, both patterns introduce significant complexity. This article examines real-world scenarios where they shine (high-contention write paths, compliance-heavy domains) and where a simple CRUD service is the right answer.',
 2, 2, DATEADD(DAY, -20, GETUTCDATE()), 1),

-- Tutorials (CategoryId = 3)
(N'Building a SOAP Blog API Step by Step',
 N'A complete walkthrough of building a production-ready WCF blog service with SQL Server.',
 N'In this tutorial we build a full CRUD blog API using WCF and SQL Server LocalDB from scratch. We start by defining domain entities (Article, Author, Category, Comment), wire up ADO.NET repositories, expose everything through a [ServiceContract], and configure basicHttpBinding in Web.config. By the end you will have a running service whose WSDL you can import into any SOAP client.',
 3, 3, DATEADD(DAY, -25, GETUTCDATE()), 1),

(N'Unit Testing WCF Services with Mock Repositories',
 N'How to write fast, isolated unit tests for your WCF service layer using constructor injection.',
 N'Because BlogService accepts repository interfaces through its constructor, testing it requires no database or HTTP server. We create in-memory fake implementations of IArticleRepository, seed them with known data, and assert that the service methods return the expected ServiceResult payloads. We cover MSTest, NUnit, and xUnit setup, show how to test validation logic, and demonstrate how to verify that repository methods are called the correct number of times.',
 1, 3, DATEADD(DAY, -15, GETUTCDATE()), 1),

-- News (CategoryId = 4)
(N'.NET 9 Released: What WCF Developers Need to Know',
 N'A summary of .NET 9 features relevant to developers maintaining legacy WCF services.',
 N'.NET 9 ships with CoreWCF 1.5 improvements, better AOT compatibility for service clients, and significant performance gains in System.Text.Xml that benefit SOAP serialisation. While full server-side WCF remains .NET Framework-only, CoreWCF continues to close the gap for migration scenarios. This roundup covers the headline features, breaking changes, and what the roadmap means for teams running WCF on .NET Framework 4.8.',
 4, 4, DATEADD(DAY, -10, GETUTCDATE()), 1),

-- Opinion (CategoryId = 5)
(N'Is SOAP Dead? A Realistic Assessment in 2025',
 N'Cutting through the hype to assess where SOAP-based services still make sense today.',
 N'REST evangelists have been declaring SOAP dead since 2007, yet billions of financial, healthcare, and government transactions still flow through SOAP endpoints every day. The reasons are pragmatic: strict schema validation, built-in WS-Security, ACID-style transactions via WS-AtomicTransaction, and contractual stability across decades of integrations. This article argues that the right choice depends on your interoperability requirements, not on what is fashionable.',
 5, 5, DATEADD(DAY, -8, GETUTCDATE()), 1),

-- Best Practices (CategoryId = 6)
(N'WCF Service Design Best Practices',
 N'Ten actionable rules for designing WCF services that are robust, versionable, and easy to consume.',
 N'1. Always set explicit Namespaces on [ServiceContract] and [DataContract] to avoid breaking WSDL changes. 2. Use [MessageParameter] to give operation parameters meaningful WSDL names. 3. Prefer [DataContract] over [Serializable] for full control over the wire format. 4. Version your contracts by adding new [DataMember] properties with IsRequired=false. 5. Return a consistent response envelope (Success + Message + Payload) rather than throwing faults for business errors. 6. Set maxReceivedMessageSize and readerQuotas explicitly. 7. Always expose a MEX endpoint for client tooling. 8. Use per-call instancing for stateless services. 9. Enable serviceDebug.includeExceptionDetailInFaults only in development. 10. Log all faults with a custom IErrorHandler.',
 2, 6, DATEADD(DAY, -5, GETUTCDATE()), 1),

(N'SQL Server Best Practices for WCF Data Layers',
 N'Essential ADO.NET and SQL Server patterns every WCF backend developer should follow.',
 N'Always use parameterised queries — never concatenate user input into SQL strings. Open connections as late as possible and close them immediately inside a using block. Use SCOPE_IDENTITY() (not @@IDENTITY) to retrieve the identity of the row you just inserted. Prefer DATETIME2 over DATETIME for new columns: it has a wider range and higher precision. Index foreign key columns (AuthorId, CategoryId, ArticleId) to avoid table scans on JOIN queries. Use SET NOCOUNT ON in stored procedures to suppress row-count messages and improve round-trip performance.',
 4, 6, DATEADD(DAY, -3, GETUTCDATE()), 1);";

            using (var cmd = new SqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static void SeedComments(SqlConnection conn)
        {
            const string sql = @"
INSERT INTO Comments (ArticleId, AuthorName, AuthorEmail, Content, PostedAt, IsApproved) VALUES
-- Article 1: Getting Started with WCF
(1, N'Frank Miller',    N'frank@example.com',   N'This is exactly what I needed to get my first WCF service running. Clear and concise.',        DATEADD(DAY, -58, GETUTCDATE()), 1),
(1, N'Grace Lee',       N'grace@example.com',   N'Great overview! Would love a follow-up on netTcpBinding versus basicHttpBinding.',              DATEADD(DAY, -55, GETUTCDATE()), 1),
(1, N'Henry Wilson',    N'henry@example.com',   N'Bookmarked. Finally an article that explains the [ServiceBehavior] attribute properly.',        DATEADD(DAY, -52, GETUTCDATE()), 1),

-- Article 2: SOAP Envelopes and WSDL
(2, N'Isabella Moore',  N'isa@example.com',     N'The WSDL section cleared up so much confusion. I never understood PortType vs Binding before.', DATEADD(DAY, -43, GETUTCDATE()), 1),
(2, N'Jack Taylor',     N'jack@example.com',    N'Would be great to see a worked example of a SOAP fault envelope too.',                          DATEADD(DAY, -40, GETUTCDATE()), 1),

-- Article 3: Securing WCF Services
(3, N'Karen Anderson',  N'karen@example.com',   N'We switched from transport to message security last year. This article captures the tradeoffs perfectly.', DATEADD(DAY, -28, GETUTCDATE()), 1),
(3, N'Leo Thomas',      N'leo@example.com',     N'What about OAuth 2.0 with WCF? Is that even possible?',                                        DATEADD(DAY, -25, GETUTCDATE()), 1),
(3, N'Mia Jackson',     N'mia@example.com',     N'Certificate setup on IIS is always painful — a dedicated article on that would be invaluable.', DATEADD(DAY, -22, GETUTCDATE()), 1),

-- Article 4: Clean Architecture in .NET
(4, N'Noah White',      N'noah@example.com',    N'Best explanation of clean architecture in a .NET context I have read. The diagram in my head finally clicked.', DATEADD(DAY, -48, GETUTCDATE()), 1),
(4, N'Olivia Harris',   N'olivia@example.com',  N'How do you handle cross-cutting concerns like logging in the domain layer without adding dependencies?', DATEADD(DAY, -45, GETUTCDATE()), 1),

-- Article 5: Repository Pattern
(5, N'Paul Martin',     N'paul@example.com',    N'The unit-of-work section is gold. We had a nasty partial-update bug that this pattern would have prevented.', DATEADD(DAY, -32, GETUTCDATE()), 1),
(5, N'Quinn Thompson',  N'quinn@example.com',   N'Do you recommend this over Entity Framework for new projects?',                                  DATEADD(DAY, -30, GETUTCDATE()), 1),

-- Article 6: CQRS and Event Sourcing
(6, N'Rachel Garcia',   N'rachel@example.com',  N'Finally someone who admits CQRS is overkill for most CRUD apps. Refreshingly honest.',           DATEADD(DAY, -18, GETUTCDATE()), 1),
(6, N'Samuel Martinez', N'samuel@example.com',  N'Event sourcing saved our audit trail requirements but the eventual consistency took months to get right.', DATEADD(DAY, -15, GETUTCDATE()), 1),

-- Article 7: Building a SOAP Blog API
(7, N'Tina Robinson',   N'tina@example.com',    N'Followed this tutorial start to finish and had a working service in under two hours. Excellent.',  DATEADD(DAY, -23, GETUTCDATE()), 1),
(7, N'Uma Clark',       N'uma@example.com',     N'The ADO.NET repository section is very clean. Easier to follow than most ORM-heavy tutorials.',   DATEADD(DAY, -20, GETUTCDATE()), 1),

-- Article 9: .NET 9 News
(9, N'Victor Lewis',    N'victor@example.com',  N'CoreWCF is really picking up steam. Our team is finally planning a migration off .NET Framework.',  DATEADD(DAY, -8, GETUTCDATE()), 1),

-- Article 10: Is SOAP Dead?
(10, N'Wendy Walker',   N'wendy@example.com',   N'SWIFT, HL7, and every major bank still runs SOAP. Anyone calling it dead has never worked in finance.', DATEADD(DAY, -6, GETUTCDATE()), 1),
(10, N'Xander Hall',    N'xander@example.com',  N'Agree on healthcare. Our hospital information system would cost millions to migrate off SOAP.',      DATEADD(DAY, -5, GETUTCDATE()), 1),

-- Article 11: WCF Best Practices
(11, N'Yara Allen',     N'yara@example.com',    N'Rule 5 about the consistent response envelope changed how we design all our services. Thank you.',   DATEADD(DAY, -3, GETUTCDATE()), 1),
(11, N'Zach Young',     N'zach@example.com',    N'The IErrorHandler tip is underrated. Centralised fault logging saved us hours of debugging.',        DATEADD(DAY, -2, GETUTCDATE()), 1);";

            using (var cmd = new SqlCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }
    }
}
