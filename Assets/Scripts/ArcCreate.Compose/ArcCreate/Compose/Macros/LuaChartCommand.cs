using System.Collections.Generic;
using System.Linq;
using ArcCreate.ChartFormat;
using ArcCreate.Compose.History;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-exposed batch of chart event and timing group edits that is committed as one undoable history command.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	[EmmyDoc("An editing command that can be undone / redone")]
	[EmmyGroup("Macros")]
	public class LuaChartCommand
	{
	    private List<LuaChartEvent> addedEvents;
	
	    private List<LuaChartEvent> removedEvents;
	
	    private List<LuaChartEvent> editedEvents;
	
	    private List<LuaTimingGroup> addedTG;
	
	    private List<LuaTimingGroup> removedTG;
	
	    private List<LuaTimingGroup> editedTG;
	
	    /// <summary>Maps each target timing group to the added/edited events that should be reassigned to it on commit.</summary>
	    private readonly Dictionary<LuaTimingGroup, List<LuaChartEvent>> groupAssignment = new Dictionary<LuaTimingGroup, List<LuaChartEvent>>();
	
	    [EmmyDoc("The command name which is displayed to the user")]
	    public string Name { get; set; }
	
	    [MoonSharpHidden]
	    public LuaChartCommand(string name = null, List<LuaChartEvent> addedEvents = null, List<LuaChartEvent> removedEvents = null, List<LuaChartEvent> editedEvents = null, List<LuaTimingGroup> addedTG = null, List<LuaTimingGroup> removedTG = null, List<LuaTimingGroup> editedTG = null)
	    {
	        Name = name;
	        this.addedEvents = ((addedEvents != null) ? addedEvents : new List<LuaChartEvent>());
	        this.removedEvents = ((removedEvents != null) ? removedEvents : new List<LuaChartEvent>());
	        this.editedEvents = ((editedEvents != null) ? editedEvents : new List<LuaChartEvent>());
	        this.addedTG = ((addedTG != null) ? addedTG : new List<LuaTimingGroup>());
	        this.removedTG = ((removedTG != null) ? removedTG : new List<LuaTimingGroup>());
	        this.editedTG = ((editedTG != null) ? editedTG : new List<LuaTimingGroup>());
	    }
	
	    /// <summary>Merges another command's pending event, timing group, and assignment lists into this one and returns this for chaining.</summary>
	    [EmmyDoc("Combine both command to be executed at once.")]
	    public LuaChartCommand Add(LuaChartCommand other)
	    {
	        addedEvents.AddRange(other.addedEvents);
	        removedEvents.AddRange(other.removedEvents);
	        editedEvents.AddRange(other.editedEvents);
	        addedTG.AddRange(other.addedTG);
	        removedTG.AddRange(other.removedTG);
	        editedTG.AddRange(other.editedTG);
	        foreach (KeyValuePair<LuaTimingGroup, List<LuaChartEvent>> pair in other.groupAssignment)
	        {
	            if (!groupAssignment.ContainsKey(pair.Key))
	            {
	                groupAssignment.Add(pair.Key, pair.Value);
	                continue;
	            }
	
	            groupAssignment[pair.Key].AddRange(pair.Value);
	        }
	
	        return this;
	    }
	
	    [EmmyDoc("Assign all events under this command to a timing group on command execution. Useful for assign to newly created timing group.")]
	    public LuaChartCommand WithTimingGroup(LuaTimingGroup timingGroup)
	    {
	        if (!groupAssignment.ContainsKey(timingGroup))
	        {
	            List<LuaChartEvent> events = new List<LuaChartEvent>();
	            events.AddRange(addedEvents);
	            events.AddRange(editedEvents);
	            groupAssignment.Add(timingGroup, events);
	            return this;
	        }
	
	        groupAssignment[timingGroup].AddRange(addedEvents);
	        groupAssignment[timingGroup].AddRange(editedEvents);
	        return this;
	    }
	
	    /// <summary>Applies timing group and event changes, then records the combined undoable command in history without executing it again.</summary>
	    [EmmyDoc("Execute the command.")]
	    public void Commit()
	    {
	        List<ICommand> commands = new List<ICommand>();
	
	        foreach (LuaTimingGroup timingGroup in removedTG)
	        {
	            if (timingGroup.Instance != null)
	            {
	                RemoveTimingGroupCommand command = new RemoveTimingGroupCommand("Macro", timingGroup.Instance);
	                command.Execute();
	                commands.Add(command);
	                timingGroup.Instance = null;
	            }
	        }
	
	        foreach (LuaTimingGroup timingGroup in editedTG)
	        {
	            if (timingGroup.Instance != null)
	            {
	                GroupProperties properties = new GroupProperties(timingGroup.ToProperty());
	                EditTimingGroupProperitesCommand command = new EditTimingGroupProperitesCommand("Macro", timingGroup.Instance, properties);
	                command.Execute();
	                commands.Add(command);
	                timingGroup.SetProperties(timingGroup.Instance.GroupProperties.ToRaw());
	            }
	        }
	
	        foreach (LuaTimingGroup timingGroup in addedTG)
	        {
	            if (timingGroup.Instance == null)
	            {
	                List<TimingGroup> timingGroups = Services.Gameplay.Chart.TimingGroups;
	                TimingGroup newTimingGroup = new TimingGroup(timingGroups.Count);
	                newTimingGroup.Load();
	                newTimingGroup.SetProperties(timingGroup.ToProperty());
	                AddTimingGroupCommand command = new AddTimingGroupCommand("Macro", newTimingGroup);
	                command.Execute();
	                commands.Add(command);
	                timingGroup.Instance = newTimingGroup;
	            }
	        }
	
	        foreach (KeyValuePair<LuaTimingGroup, List<LuaChartEvent>> assignment in groupAssignment)
	        {
	            LuaTimingGroup timingGroup = assignment.Key;
	            foreach (LuaChartEvent chartEvent in assignment.Value)
	            {
	                chartEvent.TimingGroup = timingGroup.Instance.GroupNumber;
	            }
	        }
	
	        HashSet<ArcEvent> remove = new HashSet<ArcEvent>();
	        HashSet<ArcEvent> add = new HashSet<ArcEvent>();
	        Dictionary<ArcEvent, ArcEvent> update = new Dictionary<ArcEvent, ArcEvent>();
	
	        foreach (LuaChartEvent chartEvent in removedEvents)
	        {
	            if (chartEvent.Instance != null)
	            {
	                remove.Add(chartEvent.Instance);
	                chartEvent.SetInstance(null);
	            }
	        }
	
	        foreach (LuaChartEvent chartEvent in addedEvents)
	        {
	            if (chartEvent.Instance == null)
	            {
	                ArcEvent instance = chartEvent.CreateInstance();
	                add.Add(instance);
	                chartEvent.SetInstance(instance);
	            }
	        }
	
	        foreach (LuaChartEvent chartEvent in editedEvents)
	        {
	            if (chartEvent.Instance != null)
	            {
	                ArcEvent instance = chartEvent.CreateInstance();
	                if (!update.ContainsKey(chartEvent.Instance))
	                {
	                    update.Add(chartEvent.Instance, instance);
	                }
	                else
	                {
	                    update[chartEvent.Instance] = instance;
	                }
	            }
	        }
	
	        HashSet<(ArcEvent, ArcEvent)> updatePairs = update
	            .Select(pair => (pair.Key, pair.Value))
	            .ToHashSet();
	        EventCommand eventCommand = new EventCommand("Macro", add, remove, updatePairs);
	        eventCommand.Execute();
	        commands.Add(eventCommand);
	
	        string name = Name ?? "macro";
	        ICommand[] commandArray = commands.ToArray();
	        CombinedCommand combinedCommand = new CombinedCommand(name, commandArray);
	        Services.History.AddCommandWithoutExecuting(combinedCommand);
	    }
	}
	
}