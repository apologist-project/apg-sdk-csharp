namespace Apologist;

public partial interface IAgentClient
{
    public IChatClient Chat { get; }
    public ICorpusClient Corpus { get; }
    public IEvaluatorsClient Evaluators { get; }
    public ICtAsClient CtAs { get; }
    public IUsersClient Users { get; }
    public IBenchmarksClient Benchmarks { get; }
    public IAgentOperationsClient Agent { get; }
    public IConversationsClient Conversations { get; }
    public IChannelsClient Channels { get; }
    public ISharesClient Shares { get; }
}
