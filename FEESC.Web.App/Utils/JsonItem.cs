using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;

namespace FEESC.Web.App.Utils
{
    public class JsonItem
    {
        public string Nome { get; set; }
        public object Valor { get; set; }

        public JsonItem()
        {

        }

        public JsonItem(string nome, object valor)
        {
            this.Nome = nome;
            this.Valor = valor;
        }

        public static JToken RenderizaJson(object T)
        {
            JToken token = null;
            if (T is IList &&
                T.GetType().IsGenericType &&
                T.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(List<>)))
            {
                JArray lista = RenderizaLista(RetornaListaConvertida((IList)T));
                token = lista;
            }
            else
            {
                JObject obj = RenderizaObjeto(RetornaObjetoConvertido(T));
                token = obj;
            }

            return token;
        }

        public static JObject RenderizaObjeto(List<JsonItem> objeto)
        {
            JObject obj = new JObject();
            foreach (var item in objeto)
            {
                if (item.Valor is List<JsonItem>)
                    obj.Add(new JProperty(item.Nome, RenderizaObjeto((List<JsonItem>)item.Valor)));
                else if (item.Valor is IList &&
                item.Valor.GetType().IsGenericType &&
                item.Valor.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(List<>)))
                    obj.Add(new JProperty(item.Nome, RenderizaLista(RetornaListaConvertida((IList)item.Valor))));
                else
                    obj.Add(new JProperty(item.Nome, item.Valor));
            }

            return obj;
        }

        public static JArray RetornaListaHashtableConvertidoArray(IList<Hashtable> listaHashtable)
        {
            JArray array = new JArray();
            if (listaHashtable == null)
            {
                return array;
            }
            foreach (Hashtable ht in listaHashtable)
            {
                JObject obj = new JObject();
                foreach (object htKey in ht.Keys)
                {
                    obj.Add(new JProperty(htKey.ToString(), ht[htKey]));
                }
                array.Add(obj);
            }
            return array;
        }

        public static JObject RetornaHashtableConvertidoObject(Hashtable hashtable)
        {
            JObject obj = new JObject();

            if (hashtable == null || hashtable.Count.Equals(0))
            {
                return null;
            }
            foreach (object htKey in hashtable.Keys)
            {
                obj.Add(new JProperty(htKey.ToString(), hashtable[htKey]));
            }
            return obj;
        }

        public static JArray RenderizaLista(List<List<JsonItem>> lista)
        {
            JArray arr = new JArray();
            foreach (var item in lista)
            {
                JObject obj = RenderizaObjeto(item);
                arr.Add(obj);
            }

            return arr;
        }

        public static List<List<JsonItem>> RetornaListaConvertida(IList T)
        {
            List<List<JsonItem>> listaItens = new List<List<JsonItem>>();
            foreach (var item in T)
            {
                if (item is Hashtable)
                {
                    List<JsonItem> itemConvertido = RetornaHashtableConvertido((Hashtable)item);
                    listaItens.Add(itemConvertido);
                }
                else
                {
                    List<JsonItem> itemConvertido = RetornaObjetoConvertido(item);
                    listaItens.Add(itemConvertido);
                }
            }

            return listaItens;
        }

        public static List<JsonItem> RetornaHashtableConvertido(Hashtable hashtable)
        {
            List<JsonItem> listaRetorno = new List<JsonItem>();

            var props = hashtable.Keys;

            foreach (var prop in props)
            {
                listaRetorno.Add(new JsonItem(prop.ToString(), hashtable[prop.ToString()]));
            }

            return listaRetorno;
        }

        public static List<JsonItem> RetornaObjetoConvertido(object T)
        {
            List<JsonItem> listaRetorno = new List<JsonItem>();

            Type type = T.GetType();
            IList<PropertyInfo> props = new List<PropertyInfo>(type.GetProperties());

            foreach (PropertyInfo prop in props)
            {
                object propValue = prop.GetValue(T, null);
                listaRetorno.Add(new JsonItem(prop.Name, propValue));
            }

            return listaRetorno;
        }
    }
}