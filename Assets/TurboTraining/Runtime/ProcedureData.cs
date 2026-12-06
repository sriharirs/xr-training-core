using System;
using System.Collections.Generic;

namespace TurboTraining
{
    /// <summary>One step of the training procedure.</summary>
    [Serializable]
    public class ProcedureStep
    {
        public string stepId;
        public string instruction;
        public string requiredInteractableId;
        public string hint;
        public float weight = 1f;
    }

    /// <summary>
    /// Illustrative, invented start-up sequence for a generic turbo compressor.
    /// Not a real operating procedure. (Sprint doc B4, Plan B: hard-coded list.)
    /// </summary>
    public static class ProcedureData
    {
        static ProcedureStep S(string stepId, string instruction, string interactableId, string hint)
        {
            return new ProcedureStep
            {
                stepId = stepId,
                instruction = instruction,
                requiredInteractableId = interactableId,
                hint = hint,
                weight = 1f
            };
        }

        public static List<ProcedureStep> CreateDefault()
        {
            return new List<ProcedureStep>
            {
                S("s01", "Check the lube oil level.",                       "lube_oil_gauge",      "The left white gauge on the control panel."),
                S("s02", "Start the auxiliary lube oil pump.",               "aux_pump_button",     "The red button on the panel."),
                S("s03", "Check lube oil pressure is above the minimum.",    "lube_pressure_gauge", "The right white gauge on the control panel."),
                S("s04", "Open the seal gas supply.",                        "seal_gas_valve",      "The blue valve at the left end of the pipe."),
                S("s05", "Verify the suction valve is open.",                "suction_valve",       "The first white valve on the pipe."),
                S("s06", "Verify the discharge valve is closed.",            "discharge_valve",     "The second white valve, at the far right of the pipe."),
                S("s07", "Open the recycle valve.",                          "recycle_valve",       "The yellow valve above the pipe."),
                S("s08", "Start the driver.",                                "driver_start_button", "The green button on the panel."),
                S("s09", "Monitor vibration and bearing temperature.",       "vibration_panel",     "The dark monitor at the lower left of the panel."),
                S("s10", "Slowly close the recycle valve.",                  "recycle_valve",       "The yellow valve above the pipe."),
                S("s11", "Open the discharge valve.",                        "discharge_valve",     "The second white valve, at the far right of the pipe."),
            };
        }
    }
}
