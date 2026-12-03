# BlindSpot - OWASP API Security Audit

## Scope

Security assessment of the BlindSpot academic MVP.

Reference: OWASP API Security Top 10 - 2023.

## Risk assessment

| Risk | Implemented controls | Residual risk |
|---|---|---|
| API1 - Broken Object Level Authorization | Resource existence and zone membership validation | Institutional tenant isolation is not implemented |
| API2 - Broken Authentication | JWT validation, password hashing, login rate limiting, token expiration | No MFA or centralized token revocation |
| API3 - Broken Object Property Level Authorization | Explicit request DTOs and validation | Future editable resources require additional authorization |
| API4 - Unrestricted Resource Consumption | Request size limits, rate limiting, computational concurrency limits, optimization limits | Large-scale and concurrent workload testing remains pending |
| API5 - Broken Function Level Authorization | Role-based authorization and planning policy | Administrator and Planner share planning permissions |
| API6 - Unrestricted Access to Sensitive Business Flows | Authentication, validation and computational limits | Automated abuse detection is not implemented |
| API7 - Server Side Request Forgery | No general-purpose user-controlled URL fetching | Future external integrations require URL validation |
| API8 - Security Misconfiguration | Environment-based secrets, security headers, non-root API container and local port binding | HTTPS and production secrets management remain pending |
| API9 - Improper Inventory Management | Version-controlled API documentation and endpoint inventory | Contract completeness must be verified |
| API10 - Unsafe Consumption of APIs | Local OSM import, geographic parsing and domain validation | External geographic data is not independently certified |

## Authentication

- JWT bearer authentication.
- HMAC SHA-256 signing.
- Issuer and audience validation.
- Token lifetime validation.
- ASP.NET Core Identity password hashing.
- Installation-specific signing keys and credentials.

## Authorization

| Operation | Administrator | Planner | Viewer |
|---|---|---|---|
| Read urban zones | Yes | Yes | Yes |
| Read pedestrian networks | Yes | Yes | Yes |
| Read mobility profiles | Yes | Yes | Yes |
| Read scenarios | Yes | Yes | Yes |
| Create scenarios | Yes | Yes | No |
| Execute simulations | Yes | Yes | No |
| Optimize schedules | Yes | Yes | No |
| Analyze critical segments | Yes | Yes | No |

## Resource protection

- Global HTTP rate limit: 120 requests per minute per observed IP.
- Login limit: 5 attempts per minute per observed IP.
- Computational concurrency limit: 4 requests per API instance.
- Maximum request body size: 1 MB.
- Maximum scenario horizon: 90 days.
- Maximum optimization interventions: 8.
- Optimization solver time limit: 30 seconds.

The solver limit does not represent a guaranteed total HTTP
response time because preprocessing is performed separately.

Behind NGINX, IP-based limits may be shared by multiple clients
unless trusted forwarded headers are explicitly configured.

## Data protection

Secrets are stored outside version-controlled source code.

The application uses PostgreSQL through Entity Framework Core.
Request models are validated before business operations.

The local deployment binds exposed ports to the loopback
interface and is not intended for direct Internet exposure.

## Container observations

- Kerberos library warning observed during PostgreSQL startup.
- Database connectivity and migrations were successful.
- ASP.NET Core Data Protection keys are not persisted.
- JWT signing keys are configured independently.

## Deployment limitations

The current product is a single-institution academic MVP.

A public production deployment requires HTTPS, secret
rotation, tenant isolation, centralized monitoring,
backup policies and additional security testing.

Previously published demonstration passwords must not be
reused in a public deployment.

## Evidence

- Authentication integration tests.
- Authorization integration tests.
- HTTP security header tests.
- Rate limiting integration tests.
- Dependency vulnerability reports.
- Docker deployment configuration.

## Conclusion

BlindSpot implements multiple preventive security controls
appropriate for its current academic scope.

This document does not constitute penetration testing,
independent certification or proof of complete OWASP compliance.
