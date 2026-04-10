UI RPG
Vienkāršs RPG kurā spēlētājs cīnās pret pretiniekiem caur UI. Nav nekādu grafiku, viss notiek caur pogām un tekstu. Spēlētājs var uzbrukt, mainīt ieročus un ieslēgt vairogu. Kad pretinieks nomirst, parādās jauns. Ja spēlētājs nomirst spēle beidzas.

OOP Principi
Mantošana
Izveidoju bāzes klasi Character.cs kurā ir viss kas vajadzīgs gan spēlētājam, gan pretiniekiem - HP, bruņas, nosaukums, un pamatmetodes kā GetHit un Heal. No Character manto Player.cs un Enemy.cs. No Enemy papildus manto Troll.cs - reģenerē 5 HP pēc katra saņemtā sitiena, un Dragon.cs - ik pēc 3 kārtām izmanto uguns elpu kas dara dubultu kaitējumu. Ieroču bāzes klase Weapon.cs, no tās manto Sword, Staff un Bow.

Enkapsulācija
Visi mainīgie klasēs ir private, piekļuve notiek caur properties.
csharppublic int CurrentHealth
{
    get { return _currentHealth; }
    protected set { _currentHealth = Mathf.Clamp(value, 0, _maxHealth); }
}
csharppublic Weapon CurrentWeapon
{
    get { return _currentWeapon; }
    set { _currentWeapon = value; }
}

Polimorfisms
Overload - viena un tā pati metode ar dažādiem parametriem.
csharppublic virtual void GetHit(int damage) { ... }
public virtual void GetHit(Weapon weapon) { ... }
Override - Player.GetHit() pārbauda vai vairogs ir aktīvs, Troll.GetHit() atjauno 5 HP pēc sitiena, Dragon.Attack() ik pēc 3 kārtām dara dubultu kaitējumu, Staff.Attack() pievieno nejaušu maģisku kaitējumu.

Abstrakcija
Weapon.cs ir abstrakta klase ar parastu metodi GetBaseDamage() un abstraktu metodi ApplyEffect().
csharppublic abstract class Weapon
{
    public int GetBaseDamage() { return _damage; }
    public abstract void ApplyEffect(Character target);
}
Sword samazina pretinieka bruņu aizsardzību uz vienu kārtu, Staff atjauno spēlētājam 5 HP, Bow apdullina pretinieku un tas izlaiž nākamo kārtu.

Papilduzdevumi
Realizēju 3 papilduzdevumus.

Vairogs un uzbrukums - spēlētājs var ieslēgt un izslēgt vairogu. Aktīvs vairogs samazina saņemto kaitējumu par 50%, taču ir 25% varbūtība ka tas tiks iznīcināts pēc sitiena. Pēc spēlētāja uzbrukuma pretinieks automātiski uzbrūk atpakaļ.
3 dažādi pretinieki - Goblin ir vājš un parādās cīņas sākumā, Troll ir stiprāks un reģenerē HP, Dragon ir visspēcīgākais un periodiski izmanto uguns elpu. Katram ir savs Attack() override.
3 ieroču tipi - Sword samazina pretinieka bruņas, Staff dara maģisku uzbrukumu un atjauno HP, Bow apdullina pretinieku.