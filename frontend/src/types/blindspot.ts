export interface Zone {
  id: string;
  name: string;
  city: string;
  country: string;
}

export interface PedestrianNode {
  id: string;
  latitude: number;
  longitude: number;
}

export interface PedestrianSegment {
  id: string;
  fromNodeId: string;
  toNodeId: string;
  distanceMeters: number;
  type: string;
  verificationStatus: string;
  streetName: string | null;
  osmWayId: number | null;
  isEstimatedGeometry: boolean;
  widthMeters: number | null;
  slopePercentage: number | null;
  stepCount: number | null;
  hasObstacle: boolean | null;
  hasCurbRamp: boolean | null;
  isSurfaceStable: boolean | null;
}

export interface Destination {
  id: string;
  nodeId: string;
  name: string;
  type: string;
  isEssential: boolean;
  sourceLatitude?: number | null;
  sourceLongitude?: number | null;
  osmNodeId?: number | null;
}

export interface UrbanNetwork {
  zone: Zone;
  nodes: PedestrianNode[];
  segments: PedestrianSegment[];
  destinations: Destination[];
}

export interface MobilityProfile {
  id: string;
  name: string;
  type: string;
  minimumWidthMeters: number | null;
  maximumSlopePercentage: number | null;
  maximumSteps: number | null;
  requiresCurbRamp: boolean;
  requiresStableSurface: boolean;
}

export interface InterventionRequest {
  name: string;
  type: string;
  startDate: string;
  durationDays: number;
  blockedSegmentIds: string[];
}

export interface CreateScenarioRequest {
  zoneId: string;
  name: string;
  startDate: string;
  endDate: string;
  interventions: InterventionRequest[];
}

export interface Intervention extends InterventionRequest {
  id: string;
  endDate: string;
}

export interface Scenario {
  id: string;
  zoneId: string;
  name: string;
  startDate: string;
  endDate: string;
  interventions: Intervention[];
}

export interface AccessibilityIndicator {
  baselineReachablePairs: number;
  retainedReachablePairs: number;
  lostPairs: number;
  ari: number | null;
}

export interface RouteResult {
  isReachable: boolean;
  distanceMeters: number | null;
  nodeIds: string[];
  segmentIds: string[];
}

export interface RouteImpact {
  originNodeId: string;
  destinationId: string;
  destinationNodeId: string;
  destinationName: string;
  isEssential: boolean;
  sourceLatitude?: number | null;
  sourceLongitude?: number | null;
  osmNodeId?: number | null;
  baselineRoute: RouteResult;
  impactedRoute: RouteResult;
  isLost: boolean;
  additionalDistanceMeters: number | null;
}

export interface DailySimulationResult {
  date: string;
  profileId: string;
  profileName: string;
  blockedSegmentIds: string[];
  indicator: AccessibilityIndicator;
  essentialDestinationIndicator: AccessibilityIndicator;
  routes: RouteImpact[];
}

export interface SimulationResult {
  scenarioId: string;
  zoneId: string;
  startDate: string;
  endDate: string;
  days: DailySimulationResult[];
  analysisMode: 'Verified' | 'Exploratory';
}

export interface OptimizationMetrics {
  lostPairDays: number;
  essentialLostPairDays: number;
  weightedCost: number;
}

export interface OptimizedIntervention {
  interventionId: string;
  name: string;
  originalStartDate: string;
  optimizedStartDate: string;
  optimizedEndDate: string;
  durationDays: number;
  blockedSegmentIds: string[];
}

export interface OptimizationResponse {
  scenarioId: string;
  status: string;
  isFeasible: boolean;
  isOptimal: boolean;
  improvementPercentage: number | null;
  originalMetrics: OptimizationMetrics;
  optimizedMetrics: OptimizationMetrics | null;
  interventions: OptimizedIntervention[];
  originalSimulation: SimulationResult;
  optimizedSimulation: SimulationResult | null;
}

export interface CriticalSegment {
  segmentId: string;
  segmentType: string;
  profileId: string;
  profileName: string;
  baselineReachablePairs: number;
  lostPairs: number;
  essentialLostPairs: number;
  ari: number | null;
  additionalDistanceMeters: number;
  weightedCost: number;
}



