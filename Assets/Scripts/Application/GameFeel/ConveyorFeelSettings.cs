namespace GreenFactory.Application
{
    public readonly struct ConveyorFeelSettings
    {
        public float BaleHitSquashScaleX { get; }
        public float BaleHitSquashScaleY { get; }
        public float BaleHitDownDurationSeconds { get; }
        public float BaleHitRecoverDurationSeconds { get; }
        public float DragPickupScale { get; }
        public float DragPickupDurationSeconds { get; }
        public float BinBounceScale { get; }
        public float BinBounceDurationSeconds { get; }
        public float BinWrongShakeOffsetPx { get; }
        public float BinWrongShakeDurationSeconds { get; }
        public float ItemReturnDurationSeconds { get; }
        public float TouchDragOffsetY { get; }
        public float MouseDragOffsetY { get; }
        public float SfxCoalesceMs { get; }

        public ConveyorFeelSettings(
            float baleHitSquashScaleX,
            float baleHitSquashScaleY,
            float baleHitDownDurationSeconds,
            float baleHitRecoverDurationSeconds,
            float dragPickupScale,
            float dragPickupDurationSeconds,
            float binBounceScale,
            float binBounceDurationSeconds,
            float binWrongShakeOffsetPx,
            float binWrongShakeDurationSeconds,
            float itemReturnDurationSeconds,
            float touchDragOffsetY,
            float mouseDragOffsetY,
            float sfxCoalesceMs)
        {
            BaleHitSquashScaleX = baleHitSquashScaleX;
            BaleHitSquashScaleY = baleHitSquashScaleY;
            BaleHitDownDurationSeconds = baleHitDownDurationSeconds;
            BaleHitRecoverDurationSeconds = baleHitRecoverDurationSeconds;
            DragPickupScale = dragPickupScale;
            DragPickupDurationSeconds = dragPickupDurationSeconds;
            BinBounceScale = binBounceScale;
            BinBounceDurationSeconds = binBounceDurationSeconds;
            BinWrongShakeOffsetPx = binWrongShakeOffsetPx;
            BinWrongShakeDurationSeconds = binWrongShakeDurationSeconds;
            ItemReturnDurationSeconds = itemReturnDurationSeconds;
            TouchDragOffsetY = touchDragOffsetY;
            MouseDragOffsetY = mouseDragOffsetY;
            SfxCoalesceMs = sfxCoalesceMs;
        }

        public static ConveyorFeelSettings CreateDefault()
        {
            return new ConveyorFeelSettings(
                baleHitSquashScaleX: 1.1f,
                baleHitSquashScaleY: 0.88f,
                baleHitDownDurationSeconds: 0.05f,
                baleHitRecoverDurationSeconds: 0.10f,
                dragPickupScale: 1.15f,
                dragPickupDurationSeconds: 0.10f,
                binBounceScale: 1.12f,
                binBounceDurationSeconds: 0.20f,
                binWrongShakeOffsetPx: 3f,
                binWrongShakeDurationSeconds: 0.16f,
                itemReturnDurationSeconds: 0.25f,
                touchDragOffsetY: -50f,
                mouseDragOffsetY: -10f,
                sfxCoalesceMs: 60f);
        }
    }
}
