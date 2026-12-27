using Rasa.Missions.Scenes;

namespace Rasa.Missions.Content.Descent
{
    [MissionScript("descent.fortuna", 1)]
    public sealed class DescentFortunaScene : ISceneScript
    {
        public SceneDecision Handle(SceneContext context, SceneObservation observation)
        {
            // The required objective's deadline fails the assignment. End the movement and
            // release the public contact in the same scene decision, before the next attempt.
            if (observation.Kind == SceneEventKind.ObjectiveDeadlineElapsed)
                return new SceneDecision(context.Run.Checkpoint,
                    new WorldIntent[] { new RemoveActorIntent("escaped", "fortuna") }, status: SceneStatus.Ended);

            return new DataSequenceScript().Handle(context, observation);
        }
    }
}
