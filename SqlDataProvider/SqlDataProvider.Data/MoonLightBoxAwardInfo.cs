using System.Runtime.CompilerServices;

namespace SqlDataProvider.Data

{
    public class MoonLightBoxAwardInfo
    {
        [CompilerGenerated]
        private int m_ParamsIssuer;

        [CompilerGenerated]
        private string exporterIssuer;

        [CompilerGenerated]
        private int iteratorIssuer;

        [CompilerGenerated]
        private int indexerIssuer;

        [CompilerGenerated]
        private string registryIssuer;

        [CompilerGenerated]
        private int mappingIssuer;

        [CompilerGenerated]
        private int procIssuer;

        [CompilerGenerated]
        private int m_InterceptorCreator;

        [CompilerGenerated]
        private int m_PrototypeCreator;

        [CompilerGenerated]
        private int tokenCreator;

        public int ItemId
        {
            [CompilerGenerated]
            get
            {
                return m_ParamsIssuer;
            }
            [CompilerGenerated]
            set
            {
                m_ParamsIssuer = value;
            }
        }

        public string Name
        {
            [CompilerGenerated]
            get
            {
                return exporterIssuer;
            }
            [CompilerGenerated]
            set
            {
                exporterIssuer = value;
            }
        }

        public int ValidDate { get; set; }

        public int SortId
        {
            [CompilerGenerated]
            get
            {
                return iteratorIssuer;
            }
            [CompilerGenerated]
            set
            {
                iteratorIssuer = value;
            }
        }

        public int Number
        {
            [CompilerGenerated]
            get
            {
                return indexerIssuer;
            }
            [CompilerGenerated]
            set
            {
                indexerIssuer = value;
            }
        }

        public int JoinLimit { get; set; }

        public string Probability
        {
            [CompilerGenerated]
            get
            {
                return registryIssuer;
            }
            [CompilerGenerated]
            set
            {
                registryIssuer = value;
            }
        }

        public int Weight
        {
            [CompilerGenerated]
            get
            {
                return mappingIssuer;
            }
            [CompilerGenerated]
            set
            {
                mappingIssuer = value;
            }
        }

        public int ConvertNum
        {
            [CompilerGenerated]
            get
            {
                return procIssuer;
            }
            [CompilerGenerated]
            set
            {
                procIssuer = value;
            }
        }

        public int IsBinds
        {
            [CompilerGenerated]
            get
            {
                return m_InterceptorCreator;
            }
            [CompilerGenerated]
            set
            {
                m_InterceptorCreator = value;
            }
        }

        public int IsShow
        {
            [CompilerGenerated]
            get
            {
                return m_PrototypeCreator;
            }
            [CompilerGenerated]
            set
            {
                m_PrototypeCreator = value;
            }
        }

        public int IsTips
        {
            [CompilerGenerated]
            get
            {
                return tokenCreator;
            }
            [CompilerGenerated]
            set
            {
                tokenCreator = value;
            }
        }
    }
}
