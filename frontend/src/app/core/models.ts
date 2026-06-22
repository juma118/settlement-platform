export interface AuthUser {
  id: string;
  email: string;
  fullName: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: AuthUser;
}

export type PropertyStatus = 'Available' | 'Pending' | 'Sold';

export interface Property {
  id: string;
  title: string;
  description?: string;
  address: string;
  city: string;
  price: number;
  status: PropertyStatus;
  imageUrl?: string;
  ownerId: string;
  ownerName: string;
  createdAt: string;
}

export type TransactionStage =
  | 'Draft' | 'Verification' | 'Payment' | 'Settlement' | 'Completed' | 'Cancelled';

export interface StageHistory {
  fromStage: TransactionStage;
  toStage: TransactionStage;
  changedBy: string;
  comment?: string;
  changedAt: string;
}

export interface Transaction {
  id: string;
  referenceCode: string;
  propertyId: string;
  propertyTitle: string;
  buyerId: string;
  buyerName: string;
  sellerId: string;
  sellerName: string;
  agentId?: string;
  agentName?: string;
  amount: number;
  stage: TransactionStage;
  allowedNextStages: TransactionStage[];
  notes?: string;
  createdAt: string;
  history: StageHistory[];
}

export interface TransactionSummary {
  transactionId: string;
  summary: string;
  keyInsights: string[];
  provider: string;
  generatedAt: string;
}
