namespace Gympro.Application.Models;

public class StripeSettings
{
    public string SecretKey { get; set; } = default!;
    public string WebhookSecret { get; set; } = default!;

    public string SuccessUrl { get; set; } =
        "http://localhost:4200/payment/success";

    public string CancelUrl { get; set; } =
        "http://localhost:4200/payment/cancel";
}