using System.Net.Http.Json;
using System.Text.Json;
using System.Text;

namespace UsuariosEscritorio;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new VentanaUsuarios());
    }
}

public class Usuario
{
    public int id { get; set; }
    public string nombre { get; set; } = "";
    public string correo { get; set; } = "";
}

public class VentanaUsuarios : Form
{
    private const string Api = "http://localhost:3000/usuarios";
    private static readonly HttpClient cliente = new();
    private readonly TextBox txtNombre = new() { Width = 220 };
    private readonly TextBox txtCorreo = new() { Width = 220 };
    private readonly ListBox lista = new() { Dock = DockStyle.Fill };
    private readonly Label estado = new() { AutoSize = true, Text = "Conecta con la API REST" };
    private List<Usuario> usuarios = new();
    private int? seleccionado = null;

    public VentanaUsuarios()
    {
        Text = "Usuarios - API REST"; Width = 720; Height = 520; StartPosition = FormStartPosition.CenterScreen;
        var principal = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
        principal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        principal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        principal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        principal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var formulario = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
        formulario.Controls.Add(new Label { Text = "Nombre:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }); formulario.Controls.Add(txtNombre);
        formulario.Controls.Add(new Label { Text = "Correo:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) }); formulario.Controls.Add(txtCorreo);
        var botones = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        var registrar = new Button { Text = "Registrar" }; registrar.Click += async (_, _) => await Guardar(false);
        var actualizar = new Button { Text = "Actualizar" }; actualizar.Click += async (_, _) => await Guardar(true);
        var eliminar = new Button { Text = "Eliminar" }; eliminar.Click += async (_, _) => await Eliminar();
        var cargar = new Button { Text = "Cargar lista" }; cargar.Click += async (_, _) => await Cargar();
        var limpiar = new Button { Text = "Limpiar" }; limpiar.Click += (_, _) => Limpiar();
        botones.Controls.AddRange(new Control[] { registrar, actualizar, eliminar, cargar, limpiar });
        lista.SelectedIndexChanged += (_, _) => { if (lista.SelectedIndex >= 0 && lista.SelectedIndex < usuarios.Count) { var u = usuarios[lista.SelectedIndex]; seleccionado = u.id; txtNombre.Text = u.nombre; txtCorreo.Text = u.correo; } };
        principal.Controls.Add(formulario, 0, 0); principal.Controls.Add(botones, 0, 1); principal.Controls.Add(estado, 0, 2); principal.Controls.Add(lista, 0, 3); Controls.Add(principal);
        Shown += async (_, _) => await Cargar();
    }

    private async Task Cargar()
    {
        try { usuarios = await cliente.GetFromJsonAsync<List<Usuario>>(Api) ?? new(); lista.Items.Clear(); foreach (var u in usuarios) lista.Items.Add($"{u.id} | {u.nombre} | {u.correo}"); estado.Text = $"Usuarios recibidos de la API: {usuarios.Count}"; }
        catch (Exception ex) { estado.Text = "Error de conexión: " + ex.Message; }
    }

    private async Task Guardar(bool editar)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text)) { estado.Text = "Escribe nombre y correo."; return; }
        if (editar && seleccionado == null) { estado.Text = "Selecciona un usuario de la lista."; return; }
        try
        {
            var datos = new { nombre = txtNombre.Text.Trim(), correo = txtCorreo.Text.Trim() };
            HttpResponseMessage respuesta = editar
                ? await cliente.PutAsJsonAsync($"{Api}/{seleccionado}", datos)
                : await cliente.PostAsJsonAsync(Api, datos);
            var texto = await respuesta.Content.ReadAsStringAsync();
            if (!respuesta.IsSuccessStatusCode) throw new Exception(texto);
            estado.Text = editar ? "Usuario actualizado." : "Usuario registrado."; Limpiar(); await Cargar();
        }
        catch (Exception ex) { estado.Text = "Error: " + ex.Message; }
    }

    private async Task Eliminar()
    {
        if (seleccionado == null) { estado.Text = "Selecciona un usuario de la lista."; return; }
        try { var r = await cliente.DeleteAsync($"{Api}/{seleccionado}"); if (!r.IsSuccessStatusCode) throw new Exception(await r.Content.ReadAsStringAsync()); estado.Text = "Usuario eliminado."; Limpiar(); await Cargar(); }
        catch (Exception ex) { estado.Text = "Error: " + ex.Message; }
    }

    private void Limpiar() { seleccionado = null; txtNombre.Clear(); txtCorreo.Clear(); lista.ClearSelected(); }
}
