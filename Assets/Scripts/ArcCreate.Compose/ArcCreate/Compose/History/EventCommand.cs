using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.History
{
	/// <summary>Undoable history command that batches additions, removals, and in-place updates of ArcEvents against the gameplay chart.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class EventCommand : ICommand
	{
		private readonly bool addAvailable;
	
		private readonly bool removeAvailable;
	
		private readonly bool updateAvailable;
	
		/// <summary>Events added to the chart on Execute and removed again on Undo.</summary>
		private readonly List<ArcEvent> add;
	
		/// <summary>Events removed from the chart on Execute and re-added on Undo.</summary>
		private readonly List<ArcEvent> remove;
	
		/// <summary>Per-event triples of live instance, cloned snapshot of the prior value, and the value to assign on Execute.</summary>
		private readonly List<(ArcEvent instance, ArcEvent oldValue, ArcEvent newValue)> update;
	
		public string Name { get; private set; }
	
		public EventCommand(string name, IEnumerable<ArcEvent> add = null, IEnumerable<ArcEvent> remove = null, IEnumerable<(ArcEvent instance, ArcEvent newValue)> update = null)
		{
			Name = name;
			this.add = add?.ToList();
			this.remove = remove?.ToList();
			this.update = update?.Select(pair => (pair.instance, pair.instance.Clone(), pair.newValue)).ToList();
			addAvailable = add?.Any() ?? false;
			removeAvailable = remove?.Any() ?? false;
			updateAvailable = update != null && update.Any();
		}
	
		public EventCommand(string name, IEnumerable<EventCommand> commands)
		{
			Name = name;
			add = new List<ArcEvent>();
			remove = new List<ArcEvent>();
			update = new List<(ArcEvent, ArcEvent, ArcEvent)>();
			foreach (EventCommand command in commands)
			{
				if (command.add != null)
				{
					add.AddRange(command.add);
				}
				if (command.remove != null)
				{
					remove.AddRange(command.remove);
				}
				if (command.update != null)
				{
					update.AddRange(command.update);
				}
			}
			addAvailable = add.Count > 0;
			removeAvailable = remove.Count > 0;
			updateAvailable = update.Count > 0;
		}
	
		/// <summary>Applies pending adds, removals, and updates, then refreshes the chart's event indexes for changed instances.</summary>
		public void Execute()
		{
			if (addAvailable)
			{
				Services.Gameplay.Chart.AddEvents(add);
			}
			if (removeAvailable)
			{
				Services.Gameplay.Chart.RemoveEvents(remove);
			}
			if (updateAvailable)
			{
				foreach (var (instance, _, newValue) in update)
				{
					instance.Assign(newValue);
				}
				Services.Gameplay.Chart.UpdateEvents(update.Select(pair => pair.instance));
			}
		}
	
		/// <summary>Reverts Execute by restoring removed events, deleting added ones, and reassigning each update's cloned old value.</summary>
		public void Undo()
		{
			if (addAvailable)
			{
				Services.Gameplay.Chart.RemoveEvents(add);
			}
			if (removeAvailable)
			{
				Services.Gameplay.Chart.AddEvents(remove);
			}
			if (updateAvailable)
			{
				foreach (var (instance, oldValue, _) in update)
				{
					instance.Assign(oldValue);
				}
				Services.Gameplay.Chart.UpdateEvents(update.Select(pair => pair.instance));
			}
		}
	}
	
}