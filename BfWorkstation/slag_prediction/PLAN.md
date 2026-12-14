# Work Plan

## Principle

The C# pipeline remains the source of data preparation. Python is used as a reproducible research layer for data audit, leakage checks, validation, modeling, and reports. Changes to C# preparation should only follow from evidence produced here.

## Phase 1: Reproducible Research Skeleton

Purpose: make every experiment rerunnable from a command line.

Deliverables:

- project layout;
- config with targets and forbidden columns;
- local and Docker run instructions;
- first audit and experiment scripts.

Status: done.

## Phase 2: Data Quality And Leakage Audit

Purpose: decide whether the exported rows are safe for modeling.

Checks:

- row/column count;
- chronological range;
- duplicate `DateBeg`;
- target availability;
- forbidden current-output fields;
- interval anomalies;
- column dictionary by role.

Status: first pass done for the latest non-ASU file and ASU file.

## Phase 3: Honest Baselines

Purpose: define the minimum useful bar for any model.

Models:

- train mean;
- last available previous slag, respecting `exist_*`;
- mean of three previous analyses with train fallback.

Status: first pass done.

## Phase 4: First Feature Ablation

Purpose: answer whether burden chemistry adds useful information beyond previous slag.

Feature sets:

- `slag_history`;
- `burden_only`;
- `slag_history_plus_burden`;
- optional `process` when ASU columns exist.

Status: first pass done with Ridge.

## Phase 5: Validation Hardening

Purpose: avoid conclusions from one lucky or unlucky holdout.

Deliverables:

- expanding walk-forward table with nested time-only alpha selection;
- metrics by fold and target;
- weighted comparison against `last_available_slag`;
- fold win rate for every candidate;
- last-block distribution and missingness drift profile.

Status: done and verified on the main and ASU TP exports.

## Phase 6: Model Expansion

Purpose: test whether nonlinear or latent-factor models help.

Candidates:

- PLS;
- ElasticNet;
- shallow tree boosting;
- neural net only after simpler models are stable.

Status: done. Residual Ridge, PLS, ElasticNet, shallow histogram boosting, and a compact MLP were evaluated. Residual Ridge passed the internal gate; the MLP did not.

## Phase 7: C# Preparation Feedback

Purpose: only then decide whether source preparation should change.

Candidate changes to evaluate before touching C#:

- prediction anchor date: `DateBeg` versus `DateEnd`;
- explicit export modes for prediction-time fields only;
- material-type separated burden exports;
- previous-only composition sums;
- ASU windows matched to physical delay hypotheses.

Status: planned.

## Phase 8: Shadow-mode Candidate

Purpose: turn the accepted research candidate into a reproducible prediction artifact without presenting it as an automatic-control model.

Deliverables:

- versioned `joblib` model and JSON metadata;
- command-line prediction for Excel/CSV exports;
- empirical 80% and 90% error estimates;
- missing-feature and out-of-range warnings;
- paired moving-block bootstrap stability report.

Status: v1 implemented and retained as the comparison checkpoint. Prospective validation on newly accumulated releases remains required before production decisions.

## Phase 9: V2 Development

Purpose: determine whether any simple, time-safe extension improves Residual Ridge v1 enough to justify a new shadow candidate.

Completed checks:

- burden alignment shifts, means, and fixed weights;
- interpretable slag-history ablation;
- separate Ridge, Elastic Net, and Huber models by component;
- normal/caution and rare-regime metrics;
- expanding versus rolling windows 400/600/800/1000;
- staged ASU TP feature-group ablation;
- temporal adaptive conformal intervals;
- moving-block bootstrap against v1.

Decision: `v1_plus_central` passed the final gate and is saved as `slag-residual-ridge-v2`. It adds only mean2/mean3 of available previous slag analyses. MAE is 0.5104 versus 0.5172 for v1, RMSE is 0.6948 versus 0.7070, all five folds improve, and the bootstrap improvement interval is `[0.0030; 0.0121]` percentage points.

Status: implementation and report complete; final standalone validator and Docker smoke remain to be executed after the command-execution limit clears.
