export enum InspectionResult { Passed = 'Passed', Failed = 'Failed', NeedsReview = 'NeedsReview' }
export enum DefectSeverity { Low = 'Low', Medium = 'Medium', High = 'High', Critical = 'Critical' }
export interface QualityInspection {
  id: number;
  productionOrderId: number;
  inspectedById?: number;
  inspectorName?: string;
  inspectionDate: string;
  result?: InspectionResult;
  notes?: string;
}
export interface DefectReport {
  id: number;
  qualityInspectionId: number;
  description: string;
  severity: DefectSeverity;
  isResolved: boolean;
  resolvedById?: number;
}
export interface QualityMetrics {
  totalInspections: number;
  passed: number;
  failed: number;
  needsReview: number;
  passRate: number;
  defectsBySeverity: Record<string, number>;
}
