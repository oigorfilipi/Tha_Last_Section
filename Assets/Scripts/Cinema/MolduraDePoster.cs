using UnityEngine;

namespace TheLastSection
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("The Last Section/Moldura de Pôster")]
    public sealed class MolduraDePoster : MonoBehaviour
    {
        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int Encaixe = Shader.PropertyToID("_Fit");
        private static readonly int TemImagem = Shader.PropertyToID("_HasImage");

        [SerializeField, Tooltip("Arraste aqui uma imagem PNG ou JPG importada no projeto.")]
        private Texture2D imagem;

        [SerializeField, HideInInspector] private MeshRenderer papel;
        [SerializeField, HideInInspector] private Vector2 abertura = new Vector2(.62f, .93f);

        private MaterialPropertyBlock propriedades;
        private bool atualizar = true;

        private void OnEnable() => AplicarImagem();

        private void OnValidate() => atualizar = true;

        private void Update()
        {
            if (atualizar)
                AplicarImagem();
        }

        private void OnDisable()
        {
            if (papel != null)
                papel.SetPropertyBlock(null);
        }

        private void AplicarImagem()
        {
            atualizar = false;
            if (papel == null)
                return;

            propriedades ??= new MaterialPropertyBlock();
            propriedades.Clear();
            propriedades.SetFloat(TemImagem, imagem != null ? 1f : 0f);
            if (imagem != null)
            {
                var proporcaoDoArquivo = (float)imagem.width / imagem.height;
                var proporcaoDaMoldura = abertura.x / abertura.y;
                var escala = proporcaoDoArquivo / proporcaoDaMoldura;
                propriedades.SetTexture(BaseMap, imagem);
                propriedades.SetVector(Encaixe, new Vector4(Mathf.Min(escala, 1f), Mathf.Min(1f / escala, 1f), 0f, 0f));
            }

            papel.SetPropertyBlock(propriedades);
        }
    }
}
