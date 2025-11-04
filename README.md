# Software Engineer Interview

Thank you for confirming your availability for the code review interview! We're eager to learn more about your coding style and problem-solving skills.

## Understanding the Code Review

Our team’s development process emphasizes collaborative code reviews. This interview will simulate that environment, giving you a taste of how we work. We've prepared a partially working solution that we'd like you to enhance before our discussion.

## The Task

* **Challenge**: In this Visual Studio project, you'll find a basic Service Registry pattern for service discovery. The task is to implement the Retry pattern (see https://docs.microsoft.com/en-us/azure/architecture/patterns/retry) to optimize network data retrieval. The Service Registry must guarantee responses within a 500-millisecond SLA, even if initial retrievals are slow.
* **Current Issue**: The simulation includes network delays of up to 2000 milliseconds, exceeding the SLA.

## Requirements
*	**Retries**: Implement up to 3 retry attempts.
*	**Timing**: All retries must complete within the 500-millisecond SLA.
* **Failure**: If all retries fail, the Service Registry should return a 500 status code.

## Submission

Please submit your updated solution and a pull request as early as possible tomorrow. This gives the team time for a thorough review.

## Code Review Discussion
* **Your Retry Approach**: We'll discuss your chosen implementation and reasoning.
*	**Alternative Patterns**: We're interested in other patterns that could improve this solution (e.g., Circuit Breaker).
*	**Storage**: We can explore practical data storage options for the Service Registry.
•	**Testing**: Let's talk about unit testing strategies to ensure pattern robustness.
Tips
*	**Familiarize Yourself**: Review the Retry pattern documentation beforehand.
*	**Think Beyond the Requirement**: Consider how your solution could evolve for real-world scenarios.
*	**Questions are Welcome!** If you need clarification on anything, feel free to ask.

We're excited to see your solution and have a productive discussion.
