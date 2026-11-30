namespace StarkBank
{
    /// <summary>
    /// FixedInvestmentPosition object
    /// <br/>
    /// The FixedInvestmentPosition object displays the consolidated position of your
    /// FixedInvestments between two dates. It is returned by FixedInvestment.Position().
    /// It is not nested in FixedInvestment because the Position method already uses that name.
    /// <br/>
    /// Attributes (return-only):
    /// <list>
    ///     <item>InitialNominalAmount [long integer]: nominal amount invested at the start date, in cents. ex: 161265163 (= R$ 1,612,651.63)</item>
    ///     <item>DepositedAmount [long integer]: amount deposited into investments in the period, in cents. ex: 1900000 (= R$ 19,000.00)</item>
    ///     <item>WithdrawnAmount [long integer]: amount withdrawn from investments in the period, in cents. ex: 417054 (= R$ 4,170.54)</item>
    ///     <item>YieldAmount [long integer]: gross yield in the period, in cents. ex: 81894 (= R$ 818.94)</item>
    ///     <item>FinalNominalAmount [long integer]: nominal amount invested at the end date, in cents. ex: 162829295 (= R$ 1,628,292.95)</item>
    ///     <item>IrPreview [long integer]: preview of the income tax (IR) due, in cents. ex: 1256365 (= R$ 12,563.65)</item>
    ///     <item>RegressiveAndFeePreview [long integer]: preview of the regressive tax and fees due, in cents. ex: 3824 (= R$ 38.24)</item>
    /// </list>
    /// </summary>
    public class FixedInvestmentPosition : StarkCore.Utils.SubResource
    {
        public long? InitialNominalAmount { get; }
        public long? DepositedAmount { get; }
        public long? WithdrawnAmount { get; }
        public long? YieldAmount { get; }
        public long? FinalNominalAmount { get; }
        public long? IrPreview { get; }
        public long? RegressiveAndFeePreview { get; }

        public FixedInvestmentPosition(long? initialNominalAmount, long? depositedAmount, long? withdrawnAmount, long? yieldAmount,
            long? finalNominalAmount, long? irPreview, long? regressiveAndFeePreview)
        {
            InitialNominalAmount = initialNominalAmount;
            DepositedAmount = depositedAmount;
            WithdrawnAmount = withdrawnAmount;
            YieldAmount = yieldAmount;
            FinalNominalAmount = finalNominalAmount;
            IrPreview = irPreview;
            RegressiveAndFeePreview = regressiveAndFeePreview;
        }

        internal static StarkCore.Utils.SubResource ResourceMaker(dynamic json)
        {
            long? initialNominalAmount = json.initialNominalAmount;
            long? depositedAmount = json.depositedAmount;
            long? withdrawnAmount = json.withdrawnAmount;
            long? yieldAmount = json.yieldAmount;
            long? finalNominalAmount = json.finalNominalAmount;
            long? irPreview = json.irPreview;
            long? regressiveAndFeePreview = json.regressiveAndFeePreview;

            return new FixedInvestmentPosition(
                initialNominalAmount: initialNominalAmount, depositedAmount: depositedAmount,
                withdrawnAmount: withdrawnAmount, yieldAmount: yieldAmount, finalNominalAmount: finalNominalAmount,
                irPreview: irPreview, regressiveAndFeePreview: regressiveAndFeePreview
            );
        }
    }
}
