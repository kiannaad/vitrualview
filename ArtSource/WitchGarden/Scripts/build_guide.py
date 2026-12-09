exec(compile(open('E:/UnityProgram/VirtualView/ArtSource/WitchGarden/Scripts/garden_lib.py',encoding='utf-8-sig').read(),'garden_lib.py','exec'))
collection('WG_14_FairyWitch')
skin=material('fairy peach skin',(.86,.51,.35),0,.47)
cream=material('dress warm ivory',(.86,.76,.6),0,.55)
cloth=material('witch violet velvet',(.16,.045,.29),0,.52)
hair=material('lavender hair',(.42,.23,.6),0,.36)
hairlight=material('hair ribbon highlight',(.62,.39,.76),0,.4)
ink=material('eyeliner aubergine',(.035,.008,.045),0,.5)
white=material('eye pearl',(.94,.87,.91),0,.25)
iris=material('amethyst iris',(.32,.07,.58),.15,.24)
blush=material('cheek rose',(.93,.36,.37),0,.6)
wingmat=material('fairy opal wing',(.73,.44,.67),.12,.25,.2,.3)
# Elliptical ring loft follows a centre line; useful for hair locks and rounded limbs.
def loft(name,sections,mat,n=24):
    vs=[]
    for x,y,z,rx,ry in sections:
        for j in range(n):
            a=j*2*pi/n;vs.append((x+rx*cos(a),y+ry*sin(a),z))
    fs=[(i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j) for i in range(len(sections)-1) for j in range(n)]
    fs+=[tuple(reversed(range(n))),tuple((len(sections)-1)*n+j for j in range(n))]
    ob=mesh(name,vs,fs,mat);sub=ob.modifiers.new('Soft character surface','SUBSURF');sub.levels=1;return ob
head=loft('Anime head',[(0,0,.886,.01,.01),(0,-.005,.912,.085,.084),(0,0,.96,.133,.111),(0,.003,1.035,.151,.12),(0,.01,1.105,.14,.118),(0,.015,1.15,.095,.085),(0,.015,1.166,.01,.01)],skin,48)
for s in [-1,1]:
    sphere('Pointed fairy ear',(s*.145,0,1.005),(.028,.018,.04),skin)
    # Surface eyes: curved pearl, iris, pupil and two specular glints.
    sphere('Eye white',(s*.062,-.108,1.024),(.044,.018,.052),white)
    sphere('Violet iris',(s*.062,-.124,1.021),(.026,.007,.037),iris)
    sphere('Eye pupil',(s*.062,-.13,1.026),(.012,.003,.026),ink)
    sphere('Large eye highlight',(s*.062-.009,-.134,1.043),(.009,.002,.011),white,16)
    sphere('Small eye highlight',(s*.062+.01,-.133,1.006),(.004,.002,.005),white,12)
    tube('Upper eyelash',[(s*.022,-.123,1.043),(s*.051,-.13,1.073),(s*.088,-.119,1.064),(s*.109,-.104,1.073)],.0045,ink)
    tube('Brow',[(s*.027,-.101,1.091),(s*.061,-.112,1.106),(s*.093,-.095,1.095)],.003,hair)
    sphere('Rosy cheek',(s*.095,-.097,.981),(.022,.003,.009),blush,16)
sphere('Tiny nose',(0,-.118,.993),(.009,.011,.014),skin,16)
sphere('Smile mouth',(0,-.106,.95),(.021,.003,.013),material('smile coral',(.36,.045,.055),0,.6),20)
tube('Smile upper lip',[(-.019,-.11,.955),(0,-.112,.951),(.019,-.11,.955)],.0017,ink)
# Hair cap and individually curved locks, with tapered points and strand ridges.
loft('Back bob cap',[(0,.029,.91,.095,.075),(0,.037,.94,.148,.11),(0,.038,1.035,.166,.134),(0,.03,1.12,.15,.13),(0,.03,1.18,.09,.08),(0,.03,1.19,.01,.01)],hair,48)
for j in range(9):
    a=pi*.08+j*pi*.84/8;x=.15*cos(a);y=.04+.12*sin(a)
    lock=loft('Wavy bob hair lock',[(x*.75,y*.8,1.13,.03,.025),(x,y,1.035,.04,.027),(x*.94,y+.012,.94,.038,.025),(x*1.16,y-.006,.912,.024,.018),(x*1.22,y-.018,.93,.002,.002)],hair,16)
for j in range(5):
    x=-.115+j*.0575
    loft('Swept pointed bang',[(x*.6,-.068,1.16,.044,.023),(x*.92,-.11,1.12,.039,.021),(x+.015,-.125,1.075+abs(x)*.16,.024,.015),(x+.035,-.123,1.06+abs(x)*.14,.001,.001)],hairlight if j%2 else hair,20)
for s in [-1,1]:
    loft('Face framing curl',[(s*.13,-.045,1.13,.03,.027),(s*.154,-.08,1.03,.04,.03),(s*.155,-.065,.94,.03,.027),(s*.187,-.055,.948,.019,.016),(s*.185,-.063,.971,.001,.001)],hair,20)
bar('Neck',(0,0,.856),(0,0,.915),.035,skin)
loft('Bodice',[(0,0,.56,.075,.053),(0,0,.68,.065,.052),(0,0,.79,.09,.06),(0,0,.85,.075,.053)],cream,32)
# Continuous dress surface with subtle radial folds and scalloped hem.
vs=[];nr,ns=20,96
for i in range(nr+1):
    t=i/nr;z=.66-.31*t;r=.07+.17*t**.8
    for j in range(ns):
        a=j*2*pi/ns;rr=r+(.003+.009*t)*cos(12*a)
        vs.append((rr*cos(a),rr*sin(a),z+.012*t**8*cos(12*a)))
fs=[(i*ns+j,i*ns+(j+1)%ns,(i+1)*ns+(j+1)%ns,(i+1)*ns+j) for i in range(nr) for j in range(ns)]
dress=mesh('Pleated scalloped dress',vs,fs,cream);so=dress.modifiers.new('Dress cloth thickness','SOLIDIFY');so.thickness=.003
tube('Dress gold scalloped hem',vs[-ns:]+[vs[-ns]],.0035,gold)
for j in range(12):
    a=j*pi/6
    leaf('Dress embroidered gold sprig',(.211*cos(a),.211*sin(a),.4),(.2*cos(a+.035),.2*sin(a+.035),.48),.012,gold)
# Open-front cape, preserving the front dress and arms.
vs=[];rows,cols=20,72
for i in range(rows+1):
    t=i/rows;r=.089+.17*t;z=.846-.49*t
    for j in range(cols+1):
        a=-pi*.22+j/cols*pi*1.44
        rr=r+.008*sin(10*a)*t
        vs.append((rr*cos(a),rr*sin(a)+.018,z+.025*t**6*cos(4*a)))
fs=[(i*(cols+1)+j,i*(cols+1)+j+1,(i+1)*(cols+1)+j+1,(i+1)*(cols+1)+j) for i in range(rows) for j in range(cols)]
cape=mesh('Open violet cape',vs,fs,cloth);so=cape.modifiers.new('Cape cloth thickness','SOLIDIFY');so.thickness=.004
for j in [0,cols]:tube('Cape front gold piping',[vs[i*(cols+1)+j] for i in range(rows+1)],.004,gold)
tube('Cape bottom gold piping',vs[-(cols+1):],.004,gold)
for s in [-1,1]:
    # Modest puffed sleeves, little cuff ruffles, separated fingers.
    shoulder=(s*.09,0,.81);elbow=(s*.17,-.005,.7);wrist=(s*.235,-.035,.635)
    bar('Sleeve arm',shoulder,wrist,.048,cream,.03)
    sphere('Puffed upper sleeve',(s*.128,0,.765),(.052,.043,.083),cream)
    ring('Sleeve gold cuff',wrist,.032,.004,gold,Vector(wrist)-Vector(shoulder))
    palm=sphere('Hand palm',(s*.257,-.04,.608),(.025,.016,.033),skin)
    for j in range(4):
        a=(s*(.251+j*.01),-.048,.596);b=(s*(.258+j*.015),-.053,.563+(j%3)*.005)
        bar('Separated finger',a,b,.0055,skin,.0038);sphere('Finger tip',b,(.004,.004,.005),skin,12)
    bar('Thumb',(s*.24,-.045,.608),(s*.229,-.062,.58),.007,skin,.005)
    bar('Lower leg',(s*.071,0,.37),(s*.072,-.004,.12),.026,skin,.022)
    sphere('Cream boot',(s*.073,-.032,.071),(.044,.075,.053),cream)
    cylinder('Boot cuff',(s*.073,0,.125),.034,.055,cloth,32)
    ring('Boot gold cuff',(s*.073,0,.15),.035,.003,gold)
    star('Boot gold seal',(s*.073,-.063,.071),.018,gold)
star('Cape throat clasp',(0,-.077,.822),.04,gold,points=4)
sphere('Clasp pearl',(0,-.088,.823),(.011,.006,.011),lightmat,16)
# Wavy broad brim with an irregular floppy cone, all continuous ring topology.
vs=[];rows,ns=14,96
for i in range(rows+1):
    t=i/rows;r=.14+.23*t
    for j in range(ns):
        a=j*2*pi/ns;vs.append((r*cos(a),r*sin(a),1.16+.018*sin(3*a)*t+.05*sin(a+.3)*t*t))
fs=[(i*ns+j,i*ns+(j+1)%ns,(i+1)*ns+(j+1)%ns,(i+1)*ns+j) for i in range(rows) for j in range(ns)]
brim=mesh('Undulating witch hat brim',vs,fs,cloth);so=brim.modifiers.new('Hat brim thickness','SOLIDIFY');so.thickness=.006
tube('Hat gold brim edge',vs[-ns:]+[vs[-ns]],.004,gold)
loft('Floppy pointed witch hat',[(0,0,1.158,.145,.14),(0,0,1.205,.133,.127),(-.012,.012,1.31,.103,.1),(-.048,.013,1.407,.075,.071),(-.116,.01,1.45,.05,.048),(-.177,0,1.398,.031,.03),(-.217,0,1.388,.019,.017),(-.231,0,1.418,.001,.001)],cloth,48)
lathe('Ivory hat ribbon',[(.143,1.18),(.139,1.203),(.132,1.225)],cream,n=64)
for j in range(12):
    a=j*pi/6;leaf('Hat ribbon gold embroidery',(.14*cos(a),.14*sin(a),1.185),(.137*cos(a+.12),.137*sin(a+.12),1.219),.009,gold)
# Four fairy wings with a curved outline, membrane, gold outline and inner veins.
for s in [-1,1]:
    for lower in [False,True]:
        root=Vector((s*.055,.065,.79));h=-.1 if lower else .24;length=.33 if lower else .42
        points=[root,root+Vector((s*length*.5,.016,h*.9)),root+Vector((s*length,.022,h)),root+Vector((s*length*.85,.01,h*.35)),root+Vector((s*length*.5,.005,-.035)),root]
        ob=mesh('Fairy wing membrane',[tuple(p) for p in points[:-1]],[(0,1,2,3,4)],wingmat);so=ob.modifiers.new('Wing membrane thickness','SOLIDIFY');so.thickness=.001
        tube('Luminous wing outline',[tuple(p) for p in points],.0028,lightmat)
        for k in [1,2,3]:tube('Fairy wing vein',[tuple(root),tuple(root.lerp(points[k],.45)+Vector((0,.004,.015))),tuple(points[k])],.0015,gold)
        for k in [1,2]:star('Wing dust jewel',root.lerp(points[2],k/3),.012,lightmat,(0,1,0))
packref('14-小魔女向导')
show('WG_14_FairyWitch',render=False);save();print('FAIRY GUIDE BUILT')

