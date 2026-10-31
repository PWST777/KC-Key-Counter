using KC_Setup.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public static class ToolStripManager {

        public static List<CR_ToolStrip> allToolStrips = new List<CR_ToolStrip>();
        public static List<Form> toolStripRefrences = new List<Form>();

        public static bool expand = false;
        public static CR_ToolStrip.Option callSource = null;

        public static void AddToolStrip(ref CR_ToolStrip addition, Form refrence) {
            allToolStrips.Add(addition);
            toolStripRefrences.Add(refrence);
        }

        public static void RemoveToolStrip(ref CR_ToolStrip subtraction, Form refrence) {
            int index = allToolStrips.IndexOf(subtraction);
            allToolStrips.RemoveAt(index);
            toolStripRefrences.RemoveAt(index);
        }

        static ToolStripManager() {
            G_Input.mouseLeftDown += MouseClick;
        }

        // 1 - We check for all instances for their status
        public static void MouseClick() {
            int actionscalled = 0;
            for(int i = 0; i < allToolStrips.Count; i++) {
                CR_ToolStrip.Option? hoveredEl = allToolStrips[i].hoveredElement;
                if (hoveredEl == null) { // If there isn't anything hovered, continue to the next element
                    continue;
                } if (allToolStrips[i].mouseOnElement) {
                    bool expandCondition = hoveredEl.type == CR_ToolStrip.Option.OptionType.Expand && (hoveredEl.hoveringOverExpansion || hoveredEl.clickAction == null);
                    if (expandCondition) ExpandToolStrip(ref hoveredEl);

                    bool actionCondition = hoveredEl.type != CR_ToolStrip.Option.OptionType.Disabled && !expandCondition;
                    if (actionCondition) { hoveredEl.clickAction?.Invoke(); actionscalled++; }
                } if (hoveredEl.type == CR_ToolStrip.Option.OptionType.Expand) {
                    ExpandToolStrip(ref hoveredEl);
                } // Unless the option expands to another toolStrip, destroy / hide it
            }
            ClickVerdict();
        }

        // 2 - We check if any instance of a tool strip had a click on an expansion element
        public static void ExpandToolStrip(ref CR_ToolStrip.Option caller) {
            callSource = caller;
            expand = true;
        }

        // 3 - We make the final click verdict
        public static void ClickVerdict() {
            if(expand) {
                // Close any other expansions open at that level
                int nestLevel = callSource.parentRef.nestingLevel;
                CloseAllStrips(nestLevel);

                callSource.ExpandSection();
            } else {
                CloseAllStrips();
            }

            expand = false;
            callSource = null;
        }

        public static void CloseAllStrips(int closeLevel = -1) {
            foreach(CR_ToolStrip strip in allToolStrips) {
                if(strip.nestingLevel > closeLevel)
                strip.HideToolStrip();
            }
        }

        public static List<CR_ToolStrip> GetAllToolstrips() {
            return allToolStrips;
        }

        public static List<Form> GetAllReferences() {
            return toolStripRefrences;
        }

        // TODO: add backgrounds and high contrast mode
    }
}
