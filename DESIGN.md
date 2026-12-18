---
name: Karataş Veteriner Kliniği
description: Fotoğraflı klinik karşılaması ve hekimlere göre randevu araması.
colors:
  petrol: "#0d3935"
  deep-petrol: "#0b322f"
  sand: "#f0ddca"
  sand-trim: "#ddc5a7"
  cream: "#f7ecdf"
  apricot: "#f8a459"
  apricot-hover: "#ffd1a7"
  ink: "#142522"
  muted: "#504436"
  field: "#fff8ef"
  field-border: "#927655"
  action-border: "#9e5324"
  danger: "#8b2525"
  warning-ink: "#492807"
typography:
  display:
    fontFamily: "Tai Heritage Pro, Georgia, serif"
    fontSize: "clamp(3.5rem, 7.2vw, 6rem)"
    fontWeight: 700
    lineHeight: 0.93
    letterSpacing: "-0.036em"
  body:
    fontFamily: "Segoe UI, system-ui, sans-serif"
rounded:
  action: "0.72rem"
  slot: "0.56rem"
  panel: "0.8rem"
components:
  button-primary:
    backgroundColor: "{colors.apricot}"
    textColor: "#13231f"
    rounded: "{rounded.action}"
    padding: "0.68rem 1.3rem"
  button-primary-hover:
    backgroundColor: "{colors.apricot-hover}"
  slot-selected:
    backgroundColor: "{colors.petrol}"
    textColor: "{colors.cream}"
    rounded: "{rounded.slot}"
---

## Overview

Karşılama alanındaki yatan köpek fotoğrafı ve serif başlık kliniğin yüzünü oluşturur. Hemen sonraki bölüm hizmet, tarih ve isteğe bağlı hekim seçimiyle uygun saatleri gösterir.

## Colors

Tüm sayfalar koyu petrol yeşili üst menüyü, kum zeminini ve krem yüzeyleri paylaşır. Form alanları daha açık krem, tablo başlıkları kum tonundadır. Petrol yeşili bağlantıları, etkin yönetim bölümlerini ve seçili saatleri vurgular. Kayısı tonu birincil işlemlerde kullanılır. Koyu metin ve açıklama renkleri tüm açık yüzeylerde okunabilirliği destekler.

## Typography

Klinik adı, karşılama başlığı ve bölüm başlıkları yerel Tai Heritage Pro yazı tipini kullanır. Form etiketleri, sonuçlar ve saatler sistem sans serif ailesiyle okunur.

## Layout

Masaüstünde karşılama metni fotoğrafın petrol yeşiline karışan sol tarafındadır. Hekim ve saatler tabloda yan yana gelir. Telefonda fotoğraf metnin altına, saatler ilgili hekimin adının altına yerleşir.

## Components

Saat seçenekleri odaklanabilir radyo düğmeleridir. Seçim, petrol zemine ek olarak bir onay işaretiyle gösterilir. Sonuç özetindeki tarih, hekim, hizmet, süre ve ücret gerçek randevu verilerinden gelir.
