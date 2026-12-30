# PlayMode hang / failure evidence excerpt

This excerpt is derived from the real Unity batchmode logs in `E:/Game_AI_Agent/GreyRidge/GR_DEV_01/out/round6_rework_tests/` (not fabricated). Full attempt logs are large; the PASS and attempt-4 logs are published under `TESTS/LOGS/`.

## Attempt 1 (hung, terminated, no XML)

Source: `playmode.log` (local; tail excerpt):

```text
[P1] SCHED frame_id=613 time_ms=10698.6 scheduler_cycle_id=42 task_id=685 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=0 squad_id=1 queued_at_cycle=42 queued_cycles=0 wait_ms=50.6 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.003 main_thread_ms=0.003 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=3 note=-
[P1] SCHED frame_id=613 time_ms=10698.6 scheduler_cycle_id=42 task_id=686 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=1 squad_id=1 queued_at_cycle=42 queued_cycles=0 wait_ms=50.6 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=2 note=-
[P1] SCHED frame_id=613 time_ms=10698.6 scheduler_cycle_id=42 task_id=687 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=2 squad_id=1 queued_at_cycle=42 queued_cycles=0 wait_ms=50.6 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=1 note=-
[P1] SCHED frame_id=613 time_ms=10698.6 scheduler_cycle_id=42 task_id=688 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=3 squad_id=1 queued_at_cycle=42 queued_cycles=0 wait_ms=50.6 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=0 note=-
[OnDemand] Worker 0: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 0 at /Logs.
Starting new worker id: 2 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW2.log
[OnDemand] Worker 1: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 1 at /Logs.
Starting new worker id: 3 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW3.log
[OnDemand] Worker 2: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 2 at /Logs.
Starting new worker id: 4 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW4.log
[OnDemand] Worker 3: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 3 at /Logs.
Starting new worker id: 5 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW5.log
```

## Attempt 2 (hung, terminated, no XML)

Source: `playmode_run2.log` (local; tail excerpt):

```text
[P1] SCHED frame_id=48 time_ms=1121.2 scheduler_cycle_id=4 task_id=73 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=0 squad_id=0 queued_at_cycle=4 queued_cycles=0 wait_ms=33.3 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.003 main_thread_ms=0.003 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=7 note=-
[P1] SCHED frame_id=48 time_ms=1121.2 scheduler_cycle_id=4 task_id=74 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=1 squad_id=0 queued_at_cycle=4 queued_cycles=0 wait_ms=33.3 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=6 note=-
[P1] SCHED frame_id=48 time_ms=1121.2 scheduler_cycle_id=4 task_id=75 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=2 squad_id=0 queued_at_cycle=4 queued_cycles=0 wait_ms=33.3 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=5 note=-
[P1] SCHED frame_id=48 time_ms=1121.2 scheduler_cycle_id=4 task_id=76 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=3 squad_id=0 queued_at_cycle=4 queued_cycles=0 wait_ms=33.3 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=4 note=-
[P1] SCHED frame_id=49 time_ms=1137.8 scheduler_cycle_id=4 task_id=77 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=0 squad_id=1 queued_at_cycle=4 queued_cycles=0 wait_ms=50.0 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.003 main_thread_ms=0.003 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=3 note=-
[P1] SCHED frame_id=49 time_ms=1137.8 scheduler_cycle_id=4 task_id=78 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=1 squad_id=1 queued_at_cycle=4 queued_cycles=0 wait_ms=50.0 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.002 main_thread_ms=0.002 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=2 note=-
[P1] SCHED frame_id=49 time_ms=1137.8 scheduler_cycle_id=4 task_id=79 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=2 squad_id=1 queued_at_cycle=4 queued_cycles=0 wait_ms=50.0 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=1 note=-
[P1] SCHED frame_id=49 time_ms=1137.8 scheduler_cycle_id=4 task_id=80 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=3 squad_id=1 queued_at_cycle=4 queued_cycles=0 wait_ms=50.0 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=3 queue_depth=0 note=-
[OnDemand] Worker 0: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 0 at /Logs.
Starting new worker id: 2 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW2.log
[OnDemand] Worker 1: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 1 at /Logs.
Starting new worker id: 3 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW3.log
```

## Attempt 3 (hung, terminated, no XML)

Source: `playmode_run3.log` (local; tail excerpt):

```text
[P1] SCHED frame_id=17 time_ms=601.3 scheduler_cycle_id=2 task_id=37 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=0 squad_id=1 queued_at_cycle=2 queued_cycles=0 wait_ms=16.8 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.003 main_thread_ms=0.003 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=1 queue_depth=11 note=-
[P1] SCHED frame_id=17 time_ms=601.3 scheduler_cycle_id=2 task_id=38 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=1 squad_id=1 queued_at_cycle=2 queued_cycles=0 wait_ms=16.8 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=1 queue_depth=10 note=-
[P1] SCHED frame_id=17 time_ms=601.3 scheduler_cycle_id=2 task_id=39 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=2 squad_id=1 queued_at_cycle=2 queued_cycles=0 wait_ms=16.8 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=1 queue_depth=9 note=-
[P1] SCHED frame_id=17 time_ms=601.3 scheduler_cycle_id=2 task_id=40 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=3 squad_id=1 queued_at_cycle=2 queued_cycles=0 wait_ms=16.8 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=1 queue_depth=8 note=-
[P1] SCHED frame_id=18 time_ms=618.1 scheduler_cycle_id=2 task_id=41 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=0 squad_id=0 queued_at_cycle=2 queued_cycles=0 wait_ms=33.7 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.003 main_thread_ms=0.003 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=7 note=-
[P1] SCHED frame_id=18 time_ms=618.1 scheduler_cycle_id=2 task_id=42 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=1 squad_id=0 queued_at_cycle=2 queued_cycles=0 wait_ms=33.7 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=6 note=-
[P1] SCHED frame_id=18 time_ms=618.1 scheduler_cycle_id=2 task_id=43 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=2 squad_id=0 queued_at_cycle=2 queued_cycles=0 wait_ms=33.7 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=5 note=-
[P1] SCHED frame_id=18 time_ms=618.1 scheduler_cycle_id=2 task_id=44 task_type=EnemyPerception priority_initial=P3 priority_effective=P3 unit_id=3 squad_id=0 queued_at_cycle=2 queued_cycles=0 wait_ms=33.7 budget_slice_ms=0.075 worker_budget_ms=0.20 worker_wall_ms=0.001 main_thread_ms=0.001 result=done starvation_promoted=false forced_insert=false budget_exhausted=false deferred_to_next_frame=true decision_latency_frames=2 queue_depth=4 note=-
[OnDemand] Worker 0: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 0 at /Logs.
Starting new worker id: 2 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW2.log
[OnDemand] Worker 1: WorkerState(Connecting), ImporterState(Initializing) worker timed out connecting with editor - while handling importAddress Guid(00000000000000000000000000000000) Importer(-2,00000000000000000000000000000000) - path  - see the AssetImportWorker log for worker 1 at /Logs.
Starting new worker id: 3 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW3.log
```

## Attempt 4 (completed 73/74)

Source: `playmode_run4.log` (selected real log lines):

```text
Starting new worker id: 0 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW0.log
Starting new worker id: 1 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW1.log
Starting new worker id: 2 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW2.log
Starting new worker id: 3 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW3.log
Test run completed. Exiting with code 2 (Failed). One or more tests failed.
```

## Attempt 5 (completed 74/74)

Source: `playmode_run5.log` (selected real log lines):

```text
Starting new worker id: 0 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW0.log
Starting new worker id: 1 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW1.log
Starting new worker id: 2 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW2.log
Starting new worker id: 3 with log in E:/Game_AI_Agent/GreyRidgeGame_DEV01/Logs/AssetImportWorkerHW3.log
```

## Unity AssetImportWorker UDS fatal error sample (current Editor logs)

Source: `DEV01/Logs/AssetImportWorkerHW1.log` (copied while troubleshooting; this class of error was observed during the failed PlayMode/build worker attempts):

```text
Failed to initialise UDS client in the Editor: the data store's shared state, created by another Unity process for this project, is unusable. Close all Unity processes for this project and try again.
Fatal Error! Failed to initialise UDS client in the Editor: the data store's shared state, created by another Unity process for this project, is unusable. Close all Unity processes for this project and try again.
```

