#pragma once

#include <CamerasPlugin/Core/CameraTypes.h>
#include <Foundation/Time/Time.h>
#include <Foundation/Types/Variant.h>

/// Helpers the camera modifier implementations share.
namespace plCameraModifierHelpers
{
  /// The default value of a modifier's 'Views' property.
  inline plVariant ViewsDefault(plBitflags<plCameraViewKind> views)
  {
    return plVariant(static_cast<plInt64>(views.GetValue()));
  }

  /// Fraction to move toward a target this frame, for an exponential approach with the given time constant.
  inline float Follow(float fDeltaSeconds, plTime timeConstant)
  {
    if (!timeConstant.IsPositive())
      return 1.0f;

    return 1.0f - plMath::Exp(-fDeltaSeconds / timeConstant.AsFloatInSeconds());
  }
} // namespace plCameraModifierHelpers
