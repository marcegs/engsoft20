import React from 'react';
import { Box, Chip, Typography, Dialog, DialogTitle, DialogContent, TextField, DialogActions, Button } from '@mui/material';
import type { Ticket } from '../types';
import { format } from 'date-fns';

interface TicketDetailProps {
  ticket: Ticket | null;
  onClose: () => void;
  onStatusChange?: (newStatus: string) => void;
}

const getStatusColor = (status: string) => {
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

const getPriorityColor = (priority: string) => {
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

export const TicketDetail: React.FC<TicketDetailProps> = ({ ticket, onClose, onStatusChange }) => {
  const [newStatus, setNewStatus] = React.useState('');

  if (!ticket) {
    return null;
  }

  const handleStatusChange = () => {
    if (newStatus && onStatusChange) {
      onStatusChange(newStatus);
      setNewStatus('');
    }
  };

  return (
    <Dialog open={!!ticket} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <span>Ticket #{ticket.id}</span>
          <Box>
            <Chip label={ticket.status} color={getStatusColor(ticket.status)} size="small" sx={{ mr: 1 }} />
            <Chip label={ticket.priority} color={getPriorityColor(ticket.priority)} size="small" />
          </Box>
        </Box>
      </DialogTitle>
      <DialogContent dividers>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
          <Box>
            <Typography variant="subtitle2" color="textSecondary">
              Título
            </Typography>
            <Typography variant="body1">{ticket.title}</Typography>
          </Box>

          <Box>
            <Typography variant="subtitle2" color="textSecondary">
              Descrição
            </Typography>
            <Typography variant="body2">{ticket.description}</Typography>
          </Box>

          <Box>
            <Typography variant="subtitle2" color="textSecondary">
              Criado em
            </Typography>
            <Typography variant="body2">{format(new Date(ticket.createdAt), 'dd/MM/yyyy HH:mm')}</Typography>
          </Box>

          <Box>
            <Typography variant="subtitle2" color="textSecondary">
              Limite SLA
            </Typography>
            <Typography variant="body2">{ticket.dueDate ? format(new Date(ticket.dueDate), 'dd/MM/yyyy HH:mm') : 'N/A'}</Typography>
          </Box>

          {ticket.rootCause && (
            <Box>
              <Typography variant="subtitle2" color="textSecondary">
                Causa Raiz
              </Typography>
              <Typography variant="body2">{ticket.rootCause}</Typography>
            </Box>
          )}

          {onStatusChange && (
            <Box>
              <TextField
                select
                label="Novo Status"
                value={newStatus}
                onChange={(e) => setNewStatus(e.target.value)}
                fullWidth
                SelectProps={{
                  native: true,
                }}
              >
                <option value="">Selecionar status</option>
                <option value="Aberto">Aberto</option>
                <option value="Em Análise">Em Análise</option>
                <option value="Em Progresso">Em Progresso</option>
                <option value="Resolvido">Resolvido</option>
                <option value="Fechado">Fechado</option>
              </TextField>
            </Box>
          )}
        </Box>
      </DialogContent>
      <DialogActions>
        {onStatusChange && (
          <Button onClick={handleStatusChange} variant="contained" disabled={!newStatus}>
            Atualizar Status
          </Button>
        )}
        <Button onClick={onClose}>Fechar</Button>
      </DialogActions>
    </Dialog>
  );
};
