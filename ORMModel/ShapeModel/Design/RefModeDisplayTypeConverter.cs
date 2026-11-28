#region Common Public License Copyright Notice
/**************************************************************************\
* Natural Object-Role Modeling Architect for Visual Studio                 *
*                                                                          *
* Copyright © ORM Solutions, LLC. All rights reserved.                     *
*                                                                          *
* The use and distribution terms for this software are covered by the      *
* Common Public License 1.0 (http://opensource.org/licenses/cpl) which     *
* can be found in the file CPL.txt at the root of this distribution.       *
* By using this software in any fashion, you are agreeing to be bound by   *
* the terms of this license.                                               *
*                                                                          *
* You must not remove this notice, or any other, from this software.       *
\**************************************************************************/
#endregion

using System;
using System.ComponentModel;
using System.Security.Permissions;
using ORMSolutions.ORMArchitect.Framework.Design;
using ORMSolutions.ORMArchitect.Core.ObjectModel;
using ORMSolutions.ORMArchitect.Core.ShapeModel;

namespace ORMSolutions.ORMArchitect.Core.ShapeModel.Design
{
	#region RefModeDisplayTypeConverter class
	/// <summary>
	/// Type converter to hide the <see cref="RefModeDisplay.HideCreateShapes"/> value
	/// if there is no current ref mode.
	/// </summary>
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[CLSCompliant(false)]
	public class RefModeDisplayTypeConverter : EnumConverter<RefModeDisplay, ORMDiagram>
	{
		/// <summary>
		/// Hide the HideCreateShapes value if the context instance does not have a current ref mode.
		/// </summary>
		public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			StandardValuesCollection baseValues = base.GetStandardValues(context);
			object instance = context.Instance;
			ObjectType objectType = null;
			ObjectTypeShape objectTypeShape;
			FactTypeShape factTypeShape;
			if (null != (objectTypeShape = instance as ObjectTypeShape))
			{
				objectType = objectTypeShape.Subject as ObjectType;
			}
			else if (null != (factTypeShape = instance as FactTypeShape))
			{
				objectType = (factTypeShape.Subject as FactType)?.NestingType;
			}
			if (objectType != null)
			{
				if (objectType.ReferenceMode == null)
				{
					return new StandardValuesCollection(new RefModeDisplay[] { RefModeDisplay.Show, RefModeDisplay.Hide });
				}
			}
			return base.GetStandardValues(context);
		}
	}
	#endregion // RefModeDisplayTypeConverter class

}
