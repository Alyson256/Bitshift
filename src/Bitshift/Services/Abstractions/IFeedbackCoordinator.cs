using System;

namespace Bitshift.Services.Abstractions
{
    public interface IFeedbackCoordinator
    {
        event Action? KofiNudgeRequested;
        void NotifyOptimizationApplied(bool allowDonationNudge = false);
        void OpenFeedbackDialog();
    }
}
