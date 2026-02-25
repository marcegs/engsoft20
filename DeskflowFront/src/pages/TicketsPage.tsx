import React from 'react';
import { Box, Container, Button, Card, CardContent, TextField, Stack, Typography } from '@mui/material';
import type { Ticket, Category } from '../types';
import { ticketService } from '../services/ticketService';
import { categoryService } from '../services/categoryService';
import { TicketList } from '../components/TicketList';
import { TicketForm } from '../components/TicketForm';
import { TicketDetail } from '../components/TicketDetail';

export const TicketsPage: React.FC = () => {
  const [tickets, setTickets] = React.useState<Ticket[]>([]);
  const [categories, setCategories] = React.useState<Category[]>([]);
  const [loading, setLoading] = React.useState(false);
  const [selectedTicket, setSelectedTicket] = React.useState<Ticket | null>(null);
  const [openForm, setOpenForm] = React.useState(false);
  const [filterStatus, setFilterStatus] = React.useState('');

  React.useEffect(() => {
    loadTickets();
    loadCategories();
  }, []);

  const loadTickets = async () => {
    setLoading(true);
    try {
      const data = await ticketService.getTickets({ status: filterStatus || undefined });
      setTickets(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error('Error loading tickets:', error);
      setTickets([]);
    } finally {
      setLoading(false);
    }
  };

  const loadCategories = async () => {
    try {
      const data = await categoryService.getCategories();
      setCategories(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error('Error loading categories:', error);
      setCategories([]);
    }
  };

  const handleCreateTicket = async (formData: any) => {
    try {
      setLoading(true);
      await ticketService.createTicket(formData);
      setOpenForm(false);
      await loadTickets();
    } catch (error) {
      console.error('Error creating ticket:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleStatusChange = async (newStatus: string) => {
    if (!selectedTicket) return;
    try {
      await ticketService.updateTicketStatus(selectedTicket.id, {
        status: newStatus as 'Aberto' | 'Em Análise' | 'Em Progresso' | 'Resolvido' | 'Fechado',
      });
      await loadTickets();
      setSelectedTicket(null);
    } catch (error) {
      console.error('Error updating status:', error);
    }
  };

  return (
    <Container maxWidth="lg">
      <Box sx={{ py: 4 }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 4 }}>
          <Typography variant="h4">Tickets</Typography>
          <Button variant="contained" onClick={() => setOpenForm(true)}>
            Novo Ticket
          </Button>
        </Box>

        <Card sx={{ mb: 2 }}>
          <CardContent>
            <Stack direction="row" spacing={2}>
              <TextField
                select
                label="Filtrar por Status"
                value={filterStatus}
                onChange={(e) => setFilterStatus(e.target.value)}
                SelectProps={{ native: true }}
              >
                <option value="">Todos</option>
                <option value="Aberto">Aberto</option>
                <option value="Em Análise">Em Análise</option>
                <option value="Em Progresso">Em Progresso</option>
                <option value="Resolvido">Resolvido</option>
                <option value="Fechado">Fechado</option>
              </TextField>
              <Button variant="outlined" onClick={loadTickets}>
                Filtrar
              </Button>
              <Button variant="text" onClick={() => { setFilterStatus(''); }}>
                Limpar
              </Button>
            </Stack>
          </CardContent>
        </Card>

        <TicketList
          tickets={tickets}
          loading={loading}
          onTicketClick={setSelectedTicket}
        />
      </Box>

      <TicketForm
        open={openForm}
        categories={categories}
        loading={loading}
        onSubmit={handleCreateTicket}
        onClose={() => setOpenForm(false)}
      />

      <TicketDetail
        ticket={selectedTicket}
        onClose={() => setSelectedTicket(null)}
        onStatusChange={handleStatusChange}
      />
    </Container>
  );
};
