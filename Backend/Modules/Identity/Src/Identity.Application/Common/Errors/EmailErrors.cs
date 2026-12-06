namespace Identity.Application.Common.Errors;

public record EmailOrConfirmationTokenIsNotValidError()
    : Error(nameof(EmailOrConfirmationTokenIsNotValidError), "Email or confirmation token is not valid");

public record EmailNotConfirmedError() : Error(nameof(EmailNotConfirmedError), "Email not confirmed");