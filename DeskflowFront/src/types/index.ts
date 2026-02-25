// User Types
export interface User {
  id: number;
  name: string;
  email: string;
  role: 'Solicitante' | 'Agente de Suporte' | 'Gerente' | 'Admin';
  departmentId?: number;
  createdAt: string;
  updatedAt?: string;
}

// Category Types
export interface Category {
  id: number;
  name: string;
  slaHours: number;
  createdAt: string;
  updatedAt?: string;
}

// Comment Types
export interface Comment {
  id: number;
  ticketId: number;
  authorId: number;
  text: string;
  isInternal: boolean;
  createdAt: string;
  updatedAt?: string;
}

// Ticket History Types
export interface TicketHistory {
  id: number;
  ticketId: number;
  userId: number;
  change: string;
  createdAt: string;
}

// Ticket Types
export interface Ticket {
  id: number;
  title: string;
  description: string;
  status: 'Aberto' | 'Em Análise' | 'Em Progresso' | 'Resolvido' | 'Fechado';
  priority: 'Baixa' | 'Média' | 'Alta' | 'Crítica';
  creatorId: number;
  assignedToId?: number;
  categoryId: number;
  createdAt: string;
  dueDate?: string;
  resolvedAt?: string;
  closedAt?: string;
  updatedAt?: string;
  rootCause?: string;
  creator?: User;
  assignedTo?: User;
  category?: Category;
  comments?: Comment[];
  histories?: TicketHistory[];
}

// API Request/Response Types
export interface CreateTicketRequest {
  title: string;
  description: string;
  priority: 'Baixa' | 'Média' | 'Alta' | 'Crítica';
  creatorId: number;
  categoryId: number;
}

export interface UpdateTicketRequest {
  title?: string;
  description?: string;
  priority?: 'Baixa' | 'Média' | 'Alta' | 'Crítica';
  assignedToId?: number;
  status?: 'Aberto' | 'Em Análise' | 'Em Progresso' | 'Resolvido' | 'Fechado';
  rootCause?: string;
}

export interface CreateCommentRequest {
  text: string;
  authorId: number;
  isInternal: boolean;
}

export interface UpdateTicketStatusRequest {
  status: 'Aberto' | 'Em Análise' | 'Em Progresso' | 'Resolvido' | 'Fechado';
}

// Pagination Types
export interface PaginatedResponse<T> {
  data: T[];
  total: number;
  page: number;
  pageSize: number;
}

// Error Types
export interface ApiError {
  message: string;
  statusCode: number;
  details?: string;
}
