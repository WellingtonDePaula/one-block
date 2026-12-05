using OneBlock.Features.Resources;
using System.Collections.Generic;

namespace OneBlock.Features.Inventory {
    public class InventoryModel {
        // Campos estáticos e constantes

        // Campos privados para o estado interno da classe
        private List<ItemSlot> _slots;
        private Dictionary<ResourceData, ItemSlot> _lookup;

        // Propriedades para acesso controlado externo
        public IReadOnlyList<ItemSlot> Slots => _slots;

        // Construtores
        public InventoryModel() {
            _slots = new();
            _lookup = new();
        }

        #region Métodos públicos e privados da lógica da classe
        public void AddItem(ResourceData resourceData, int amount = 1) {
            // Se existe o slot, adiciona nele
            if (_lookup.TryGetValue(resourceData, out ItemSlot existingSlot)) {
                existingSlot.AddAmount(amount);
                return;
            }
            // Se não existe, cria um slot, adiciona e atualiza a lista de leitura
            ItemSlot newSlot = new ItemSlot(resourceData, amount);
            _lookup.Add(resourceData, newSlot);
            _slots.Add(newSlot);
        }
        public bool HasItem(ResourceData resourceData, int minQuantity = 1) {
            return _lookup.TryGetValue(resourceData, out ItemSlot slot) && slot.Amount >= minQuantity;
        }
        #endregion
    }
}
