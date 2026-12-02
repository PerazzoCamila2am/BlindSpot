\# BlindSpot — Accessibility Model



\## Evaluation states



\- Accessible: all applicable constraints are satisfied.

\- Inaccessible: at least one known barrier exists.

\- Unknown: available information is insufficient.



\## Mobility profiles



The MVP supports three configurable mobility profiles:



\- Standard pedestrian.

\- Wheelchair.

\- Reduced mobility.



\## Evaluation criteria



\- Minimum available width.

\- Maximum slope magnitude.

\- Maximum number of steps.

\- Physical obstacles.

\- Curb ramps at pedestrian crossings.

\- Surface stability.

\- Data verification status.



\## Conservative evaluation policy



Known barriers take precedence over missing information.



Unknown or unverified segments are excluded from routes

classified as confirmed compatible by the model.



\## Default parameters



Default thresholds are experimental MVP configurations.



They do not represent legal accessibility certifications

or the individual capabilities of every person.



Thresholds must be validated against technical references

before production deployment.



\## Explainability



The evaluator returns machine-readable reason codes

that can be translated into user-facing explanations.



\## Limitations



\- Bidirectional pedestrian connections.

\- Absolute slope magnitude.

\- No individualized medical assessment.

\- No guarantee of real-world route safety.

\- Results depend on the quality of available data.

