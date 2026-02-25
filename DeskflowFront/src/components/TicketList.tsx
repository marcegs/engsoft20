import React from 'react';
import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Chip,
  Box,
  Button,
  CircularProgress,
  Typography,
} from '@mui/material';
import type { Ticket } from '../types';
import { format } from 'date-fns';

interface TicketListProps {
  tickets: Ticket[];
  loading?: boolean;
  onTicketClick?: (ticket: Ticket) => void;
}

const getStatusColor = (status: string): 'error' | 'warning' | 'info' | 'success' | 'default' => {
  switch (status) {
    case 'Aberto':
      return 'error';
    case 'Em Análise':
      return 'warning';
    case 'Em Progresso':
      return 'info';
    case 'Resolvido':
      return 'success';
    case 'Fechado':
      return 'default';
    default:
      return 'default';
  }
};

const getPriorityColor = (priority: string): 'error' | 'warning' | 'info' | 'success' | 'default' => {
  switch (priority) {
    case 'Baixa':
      return 'success';
    case 'Média':
      return 'info';
    case 'Alta':
      return 'warning';
    case 'Crítica':
      return 'error';
    default:
      return 'default';
  }
};

export const TicketList: React.FC<TicketListProps> = ({ tickets, loading, onTicketClick }) => {
  if (loading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', p: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (tickets.length === 0) {
    return (
      <Box sx={{ p: 4, textAlign: 'center' }}>
        <Typography>Nenhum ticket encontrado</Typography>
      </Box>
    );
  }

  return (
    <TableContainer component={Paper}>
      <Table>
        <TableHead>
          <TableRow sx={{ backgroundColor: '#f5f5f5' }}>
            <TableCell>#ID</TableCell>
            <TableCell>Título</TableCell>
            <TableCell>Status</TableCell>
            <TableCell>Prioridade</TableCell>
            <TableCell>Criado em</TableCell>
            <TableCell align="right">Ações</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {tickets.map((ticket) => (
            <TableRow key={ticket.id} hover>
              <TableCell>{ticket.id}</TableCell>
              <TableCell sx={{ maxWidth: 300, overflow: 'hidden', textOverflow: 'ellipsis' }}>
                {ticket.title}
              </TableCell>
              <TableCell>
                <Chip label={ticket.status} color={getStatusColor(ticket.status)} size="small" />
              </TableCell>
              <TableCell>
                <Chip label={ticket.priority} color={getPriorityColor(ticket.priority)} size="small" variant="outlined" />
              </TableCell>
              <TableCell>{format(new Date(ticket.createdAt), 'dd/MM/yyyy HH:mm')}</TableCell>
              <TableCell align="right">
                <Button size="small" variant="outlined" onClick={() => onTicketClick?.(ticket)}>
                  Ver
                </Button>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </TableContainer>
  );
};
