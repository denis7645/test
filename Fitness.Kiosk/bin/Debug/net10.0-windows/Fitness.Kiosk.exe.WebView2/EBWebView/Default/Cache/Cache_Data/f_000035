let dashboardTimer = null;
let systemTimer = null;
const REFRESH_RATE = 1000;
$(document).ready(function () {
    
    showSection('clients'); // <-- По умолчанию открываем клиентов
});;

function loadClients(){
    $('#clientsTableBody').html('<tr><td colspan="4" class="text-center">Загрузка...</td></tr>');
    $.ajax({
        url: '/api/clients',
        type: 'GET',
        success: function(data){
            let tableBody = $('#clientsTableBody');
            tableBody.empty();

            if (data.length === 0){
                tableBody.html('<tr><td colspan="4" class="text-center text-muted">Клиентов пока нет</td></tr>');
                return;
            }

            data.forEach(function(client){
                let trainerName = client.trainer ? client.trainer.fullName : '<span class="text-muted">Не назначен</span>';
                
                let row = `<tr>
                    <td>${client.code}</td>
                    <td>${client.fullName}</td>
                    <td>${client.phone}</td>
                    <td>${trainerName}</td>
                </tr>`;
                
                tableBody.append(row);
            });
        },
        error: function (xhr, status, error) {
            $('#clientsTableBody').html('<tr><td colspan="4" class="text-center text-danger">Ошибка загрузки данных</td></tr>');
            console.error("Ошибка:", error);
        }
    });
}
// Загрузка тренеров для выпадающего списка в модальном окне
function loadTrainersForModal() {
    $.ajax({
        url: '/api/trainers', // Убедитесь, что контроллер тренеров создан!
        type: 'GET',
        success: function (data) {
            let select = $('#clientTrainer');
            // Очищаем всё, кроме первой опции "Без тренера"
            select.find('option:not(:first)').remove(); 
            
            data.forEach(function(trainer) {
                select.append(`<option value="${trainer.code}">${trainer.fullName}</option>`);
            });
        }
    });
}
// Отправка формы добавления клиента
function saveClient() {
    let name = $('#clientName').val();
    let phone = $('#clientPhone').val();
    let birthDate = $('#clientBirthDate').val();
    let trainerId = $('#clientTrainer').val();

    // Формируем объект, который ждет наш C# контроллер
    let newClient = {
        fullName: name,
        phone: phone,
        birthDate: birthDate,
        trainerCode: trainerId ? parseInt(trainerId) : null // Если пусто, отправляем null
    };

    $.ajax({
        url: '/api/clients',
        type: 'POST',
        contentType: 'application/json', // Обязательно говорим, что шлем JSON
        data: JSON.stringify(newClient), // Превращаем объект JS в строку JSON
       success: function (response) {
            let modal = bootstrap.Modal.getInstance(document.getElementById('addClientModal'));
            modal.hide();
            $('#addClientForm')[0].reset();
            
            loadClients(); // Обновляем таблицу клиентов
            alert("Клиент успешно добавлен!");
            
            // Опционально: обновляем списки в других вкладках
            loadClientsForSelect(); // Обновляем список для продаж
        },
    });
}
function showSection(section) {
    
    if (dashboardTimer) clearInterval(dashboardTimer);
    if (systemTimer) clearInterval(systemTimer);

    // Скрываем все секции
    $('#clientsSection').hide();
    $('#trainersSection').hide();
    $('#salesSection').hide();
    $('#scheduleSection').hide();
    $('#directorySection').hide();
    $('#systemSection').hide();
    
    if (section === 'clients') {
        $('#clientsSection').show();
        loadClients();
    } else if (section === 'trainers') {
        $('#trainersSection').show();
        loadTrainers();
    } else if (section === 'sales') {
        $('#salesSection').show();
        loadDashboard(); 
        loadClientsForSelect();
        loadMembershipTypes();
        loadSalesJournal();
        
        // Запускаем автообновление дашборда
        dashboardTimer = setInterval(loadDashboard, REFRESH_RATE);
    } else if (section === 'schedule') {
        $('#scheduleSection').show();
        // Устанавливаем сегодняшнюю дату по умолчанию
        if (!$('#scheduleDate').val()) {
            $('#scheduleDate').val(new Date().toISOString().split('T')[0]);
        }
        loadSchedule();
    } else if (section === 'directory') {
        $('#directorySection').show();
        loadMembershipDirectory();
    } else if (section === 'system') {
        $('#systemSection').show();
        loadSystemStats();
        
        // Запускаем автообновление статистики сервера
        systemTimer = setInterval(loadSystemStats, REFRESH_RATE);
    }
}
// Заполняем список клиентов
function loadClientsForSelect() {
    $.ajax({
        url: '/api/clients',
        type: 'GET',
        success: function (data) {
            let select = $('#saleClient');
            select.find('option:not(:first)').remove();
            data.forEach(c => select.append(`<option value="${c.code}">${c.fullName}</option>`));
        }
    });
}

// Заполняем список типов абонементов
function loadMembershipTypes() {
    $.ajax({
        url: '/api/membershiptypes',
        type: 'GET',
        success: function (data) {
            let select = $('#saleType');
            select.find('option:not(:first)').remove();
            data.forEach(t => {
                select.append(`<option value="${t.code}">${t.name} (${t.price} руб.)</option>`);
            });
        }
    });
}
function sellMembership() {
    let clientCode = $('#saleClient').val();
    let typeCode = $('#saleType').val();

    if (!clientCode || !typeCode) {
        alert("Пожалуйста, выберите клиента и тип абонемента.");
        return;
    }

    let request = {
        clientCode: parseInt(clientCode),
        typeCode: parseInt(typeCode)
    };

    $.ajax({
        url: '/api/memberships',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(request),
        success: function (response) {
            alert(`Успешно! Абонемент продан до ${new Date(response.endDate).toLocaleDateString()}. Сумма: ${response.amount} руб.`);
            $('#sellMembershipForm')[0].reset();
            
            loadSalesJournal(); //Обновляем журнал продаж
        },
        error: function (xhr) {
            // Если сервер вернул ошибку (например, нет типа), покажем её
            alert("Ошибка: " + (xhr.responseText || "Не удалось продать абонемент"));
        }
    });
}
function loadSchedule() {
    let date = $('#scheduleDate').val();
    if (!date) return;

    $.ajax({
        url: `/api/scheduleslots/${date}`,
        type: 'GET',
        success: function (slots) {
            let tbody = $('#scheduleTableBody');
            tbody.empty();

            if (slots.length === 0) {
                tbody.html('<tr><td colspan="4" class="text-center text-muted">На этот день слотов нет</td></tr>');
                return;
            }

            slots.forEach(slot => {
                let bookedCount = slot.bookedClients.length;
                let freePlaces = slot.capacity - bookedCount;
                
                // Формируем список имен
                let clientsList = bookedCount > 0 
                    ? slot.bookedClients.map(c => `<span class="badge bg-secondary">${c.name}</span>`).join(' ') 
                    : '<span class="text-muted">Никто не записан</span>';

                // Статус
                let statusBadge = freePlaces > 0 
                    ? `<span class="badge bg-success">${freePlaces} мест</span>` 
                    : '<span class="badge bg-danger">Мест нет</span>';

                // Кнопка записи
                let actionButton = freePlaces > 0 
                    ? `<button class="btn btn-sm btn-primary" onclick="openBookModal(${slot.code})">Записать</button>`
                    : '<button class="btn btn-sm btn-secondary" disabled>Заполнено</button>';

                let row = `<tr>
                    <td>${slot.startTime.substring(0,5)} - ${slot.endTime.substring(0,5)}</td>
                    <td>${slot.trainerName}</td>
                    <td>${clientsList}</td>
                    <td>${statusBadge}</td>
                    <td>${actionButton}</td>
                </tr>`;
                tbody.append(row);
            });
        }
    });
}
// 1. Загрузка справочника абонементов
function loadMembershipDirectory() {
    $.ajax({
        url: '/api/membershiptypes',
        type: 'GET',
        success: function (data) {
            let tbody = $('#membershipTypesBody');
            tbody.empty();

            data.forEach(t => {
                let row = `<tr>
                    <td>${t.name}</td>
                    <td>${t.price} ₽</td>
                    <td>${t.durationsDay}</td>
                    <td>${t.type}</td> <!-- Добавил вывод типа -->
                </tr>`;
                tbody.append(row);
            });
        },
        error: function (xhr) {
            console.error("Ошибка справочника:", xhr.responseText);
            $('#membershipTypesBody').html(`<tr><td colspan="4" class="text-center text-danger">Ошибка загрузки</td></tr>`);
        }
    });
}

// 2. Загрузка журнала продаж
function loadSalesJournal() {
    $.ajax({
        url: '/api/memberships',
        type: 'GET',
        success: function (data) {
            let tbody = $('#salesJournalBody');
            tbody.empty();

            if (data.length === 0) {
                tbody.html('<tr><td colspan="4" class="text-center text-muted">Продаж пока нет</td></tr>');
                return;
            }

            data.sort((a, b) => new Date(b.saleDate) - new Date(a.saleDate));
            data.forEach(m => {
                let saleDate = new Date(m.saleDate).toLocaleDateString('ru-RU');
                let endDate = new Date(m.endDate).toLocaleDateString('ru-RU');
                let clientName = m.client ? m.client.fullName : 'Неизвестно';
                let typeName = m.type ? m.type.name : 'Неизвестно';

                let isActive = new Date(m.endDate) >= new Date();
                let statusBadge = '';
                let actionBtn = '';

                if (m.isFrozen) {
                    // Если заморожен
                    statusBadge = `<span class="badge bg-info text-dark"><i class="fas fa-snowflake"></i> Заморожен</span>`;
                    actionBtn = `<button class="btn btn-sm btn-outline-warning" onclick="unfreezeMembership(${m.code})">Разморозить</button>`;
                } else {
                    // Если не заморожен
                    if (isActive) {
                        statusBadge = '<span class="badge bg-success">Активен</span>';
                        actionBtn = `<button class="btn btn-sm btn-outline-info" onclick="openFreezeModal(${m.code})"><i class="fas fa-snowflake"></i> Заморозить</button>`;
                    } else {
                        statusBadge = '<span class="badge bg-secondary">Истек</span>';
                        actionBtn = '';
                    }
                }

                let row = `<tr>
                    <td>${saleDate}</td>
                    <td>${clientName}</td>
                    <td>${typeName}</td>
                    <td class="fw-bold">${m.amount} ₽</td>
                    <td>${endDate}</td>
                    <td>${statusBadge}</td>
                    <td>${actionBtn}</td>
                </tr>`;
                tbody.append(row);
            });
        },
        error: function (xhr) {
            console.error("Ошибка журнала:", xhr.responseText);
            $('#salesJournalBody').html(`<tr><td colspan="4" class="text-center text-danger">Ошибка загрузки</td></tr>`);
        }
    });
}

// Создание нового слота
function loadTrainersForSlotModal() {
    $.ajax({
        url: '/api/trainers',
        type: 'GET',
        success: function (data) {
            let select = $('#slotTrainer');
            select.find('option').remove();
            data.forEach(t => select.append(`<option value="${t.code}">${t.fullName}</option>`));
            // Подставляем выбранную на странице дату в модалку
            $('#slotDate').val($('#scheduleDate').val());
        }
    });
}

function saveSlot() {
    let slot = {
        trainerCode: parseInt($('#slotTrainer').val()),
        slotDate: $('#slotDate').val(),
        startTime: $('#slotStart').val(),
        endTime: $('#slotEnd').val(),
        capacity: parseInt($('#slotCapacity').val()) 
    };

    $.ajax({
        url: '/api/scheduleslots',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(slot),
        success: function () {
            bootstrap.Modal.getInstance(document.getElementById('addSlotModal')).hide();
            $('#addSlotForm')[0].reset();
            loadSchedule(); // Обновляем таблицу
        },
        error: function(xhr) { alert("Ошибка при создании: " + xhr.responseText); }
    });
}

// Открытие модалки записи и сама запись
function openBookModal(slotCode) {
    $('#bookSlotCode').val(slotCode);
    
    // Загружаем клиентов в выпадающий список
    $.ajax({
        url: '/api/clients',
        type: 'GET',
        success: function (data) {
            let select = $('#bookClientId');
            select.find('option').remove().end().append('<option value="">Выберите клиента...</option>');
            data.forEach(c => select.append(`<option value="${c.code}">${c.fullName}</option>`));
        }
    });

    let modal = new bootstrap.Modal(document.getElementById('bookModal'));
    modal.show();
}

function saveMembershipType() {
    let newType = {
        name: $('#typeName').val(),
        price: parseFloat($('#typePrice').val()),
        durationsDay: parseInt($('#typeDays').val()), // ВАЖНО: с буквой 's' (как в вашей модели)
        type: $('#typeCategory').val()
    };

    $.ajax({
        url: '/api/membershiptypes',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(newType),
        success: function () {
            // Закрываем модалку
            bootstrap.Modal.getInstance(document.getElementById('addTypeModal')).hide();
            // Очищаем форму
            $('#addTypeForm')[0].reset();
            
            // Обновляем таблицу справочника и список для продаж
            loadMembershipDirectory(); 
            loadMembershipTypes(); 
        },
        error: function (xhr) {
            alert("Ошибка при сохранении: " + xhr.responseText);
        }
    });
}

function bookClient() {
    let request = {
        clientCode: parseInt($('#bookClientId').val()),
        slotCode: parseInt($('#bookSlotCode').val())
    };

    $.ajax({
        url: '/api/bookings',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(request),
        success: function () {
            bootstrap.Modal.getInstance(document.getElementById('bookModal')).hide();
            loadSchedule(); // Обновляем расписание
            loadClients();  // <--- ДОБАВИТЬ: Обновляем список клиентов в фоне (чтобы тренер сразу отобразился)
            alert("Клиент успешно записан на тренировку!");
        },
        error: function (xhr) {
            // Если у клиента нет абонемента, сервер вернет ошибку 400
            alert(xhr.responseText || "Не удалось записать клиента");
        }
    });
}
function cancelBooking(bookingCode) {
    if (!confirm("Вы уверены, что хотите отменить запись клиента?")) {
        return; // Если пользователь нажал "Нет", выходим
    }

    $.ajax({
        url: `/api/bookings/cancel/${bookingCode}`,
        type: 'PUT',
        success: function () {
            alert("Запись успешно отменена!");
            loadSchedule(); // Обновляем таблицу, слот снова станет зеленым
        },
        error: function (xhr) {
            alert("Ошибка при отмене: " + xhr.responseText);
        }
    });
}
// 1. Загрузка статистики сервера
function loadSystemStats() {
    $.ajax({
        url: '/api/system/stats',
        type: 'GET',
        success: function (data) {
            $('#sysUptime').text(data.uptime);
            $('#sysMemory').text(data.memory);
            $('#sysThreads').text(data.threads);
            $('#sysCpuCores').text(data.processorCount);
            $('#sysOs').text(data.os);
            $('#sysDotnet').text(data.dotnetVersion);
        },
        error: function() {
            alert("Не удалось получить данные о сервере.");
        }
    });
}

// 2. Перезапуск сервера
function restartServer() {
    if (!confirm("Вы уверены? Сервер выключится, и вам нужно будет нажать F5 в Visual Studio, чтобы запустить его снова.")) {
        return;
    }

    $.ajax({
        url: '/api/system/restart',
        type: 'POST',
        success: function () {
            // Показываем сообщение
            alert("Сервер остановлен! Перейдите в Visual Studio и нажмите F5, чтобы запустить его снова.");
        },
        error: function () {
            // Если сервер упал быстрее, чем вернул ответ (что нормально при остановке)
            alert("Связь с сервером потеряна. Сервер остановлен. Нажмите F5 в Visual Studio для запуска.");
        }
    });
}

function filterClients() {
    // Получаем текст из поля поиска и переводим в нижний регистр
    let searchText = $('#clientSearchInput').val().toLowerCase();
    
    // Перебираем все строки в таблице клиентов
    $('#clientsTableBody tr').each(function() {
        // Получаем текст текущей строки и переводим в нижний регистр
        let rowText = $(this).text().toLowerCase();
        
        // Если текст строки содержит поисковый запрос, показываем её, иначе - скрываем
        if (rowText.includes(searchText)) {
            $(this).show();
        } else {
            $(this).hide();
        }
    });
}

function loadDashboard() {
    $.ajax({
        url: '/api/dashboard/stats',
        type: 'GET',
        success: function (data) {
            $('#dashTodayRevenue').text(data.todayRevenue + ' ₽');
            $('#dashTotalRevenue').text(data.totalRevenue + ' ₽');
            $('#dashTotalClients').text(data.totalClients);
            $('#dashTodayBookings').text(data.todayBookings);
            $('#dashTodaySlots').text(data.todaySlots);
        },
        error: function(xhr) {
            console.error("Ошибка статистики", xhr);
        }
    });
}
function openFreezeModal(membershipCode) {
    $('#freezeMembershipId').val(membershipCode); // Запоминаем ID абонемента
    let modal = new bootstrap.Modal(document.getElementById('freezeModal'));
    modal.show();
}

// Отправка запроса на заморозку
function freezeMembership() {
    let id = $('#freezeMembershipId').val();
    let days = parseInt($('#freezeDays').val());

    if (days < 1 || days > 90) {
        alert("Введите корректное количество дней (от 1 до 90).");
        return;
    }

    // Находим кнопку "Заморозить" в модалке и отключаем её
    let btn = $('#freezeModal').find('button[onclick="freezeMembership()"]');
    btn.prop('disabled', true).text('Сохранение...');

    $.ajax({
        url: `/api/memberships/${id}/freeze`,
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ days: days }),
        success: function (response) {
            bootstrap.Modal.getInstance(document.getElementById('freezeModal')).hide();
            let newDate = new Date(response.newEndDate).toLocaleDateString('ru-RU');
            alert(`Абонемент успешно заморожен! Новая дата окончания: ${newDate}`);
            loadSalesJournal();
        },
        error: function (xhr) {
            alert("Ошибка: " + xhr.responseText);
        },
        complete: function() {
            // Включаем кнопку обратно в любом случае (успех или ошибка)
            btn.prop('disabled', false).text('Заморозить');
        }
    });
}

function unfreezeMembership(id) {
    if (!confirm("Вы уверены, что хотите разморозить абонемент? Неиспользованные дни заморозки сгорят.")) {
        return;
    }

    $.ajax({
        url: `/api/memberships/${id}/unfreeze`,
        type: 'POST',
        success: function (response) {
            let newDate = new Date(response.newEndDate).toLocaleDateString('ru-RU');
            let msg = `Абонемент разморожен!\n`;
            if (response.refundedDays > 0) {
                msg += `Возвращено дней: ${response.refundedDays}.\n`;
            } else {
                msg += `Срок заморозки уже истек, дни не возвращены.\n`;
            }
            msg += `Новая дата окончания: ${newDate}`;
            
            alert(msg);
            loadSalesJournal(); // Обновляем таблицу
        },
        error: function (xhr) {
            alert("Ошибка: " + xhr.responseText);
        }
    });
}
function loadTrainers() {
    $.ajax({
        url: '/api/trainers',
        type: 'GET',
        success: function (data) {
            let tbody = $('#trainersTableBody');
            tbody.empty();

            if (data.length === 0) {
                tbody.html('<tr><td colspan="4" class="text-center text-muted">Тренеров пока нет</td></tr>');
                return;
            }

            data.forEach(t => {
                let row = `<tr>
                    <td>${t.code}</td>
                    <td>${t.fullName}</td>
                    <td>${t.expYears}</td>
                    <td>${t.spec}</td>
                </tr>`;
                tbody.append(row);
            });
        },
        error: function (xhr) {
            console.error(xhr.responseText);
            $('#trainersTableBody').html('<tr><td colspan="4" class="text-center text-danger">Ошибка загрузки</td></tr>');
        }
    });
}

// Сохранение нового тренера
function saveTrainer() {
    let newTrainer = {
        fullName: $('#trainerName').val(),
        expYears: parseInt($('#trainerExp').val()),
        spec: $('#trainerSpec').val()
    };

    $.ajax({
        url: '/api/trainers',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(newTrainer),
        success: function () {
            bootstrap.Modal.getInstance(document.getElementById('addTrainerModal')).hide();
            $('#addTrainerForm')[0].reset();
            loadTrainers(); // Обновляем таблицу
            
            // Также обновляем выпадающие списки, если они открыты
            loadTrainersForModal(); 
            loadTrainersForSlotModal();
        },
        error: function (xhr) {
            alert("Ошибка при сохранении: " + xhr.responseText);
        }
    });
}