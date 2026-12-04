using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Contract.Persistence;

public interface IWebhookSignatureVerifierRepository
{
    bool IsValid(string rawBody, string? signature);
}
