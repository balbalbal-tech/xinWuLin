Disassembly of section .text:

00000000004a75cb:
  4a75cb:	55                   	push   rbp
  4a75cc:	48 89 e5             	mov    rbp,rsp
  4a75cf:	48 83 ec 50          	sub    rsp,0x50
  4a75d3:	89 7d cc             	mov    DWORD PTR [rbp-0x34],edi
  4a75d6:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  4a75da:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4a75de:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  4a75e2:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4a75e9:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4a75f0:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a75f7:	00 
  4a75f8:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4a75ff:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4a7606:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  4a760b:	0f 84 bc 01 00 00    	je     4a77cd
  4a7611:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4a7616:	0f 84 b1 01 00 00    	je     4a77cd
  4a761c:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4a7621:	0f 84 a6 01 00 00    	je     4a77cd
  4a7627:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4a762a:	83 c0 01             	add    eax,0x1
  4a762d:	83 f8 04             	cmp    eax,0x4
  4a7630:	0f 87 96 01 00 00    	ja     4a77cc
  4a7636:	89 c0                	mov    eax,eax
  4a7638:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  4a763f:	00 
  4a7640:	48 8d 05 81 59 eb 00 	lea    rax,[rip+0xeb5981]        # 135cfc8
  4a7647:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  4a764a:	48 63 d0             	movsxd rdx,eax
  4a764d:	48 8d 05 74 59 eb 00 	lea    rax,[rip+0xeb5974]        # 135cfc8
  4a7654:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4a7658:	ff e0                	jmp    rax
  4a765a:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  4a7661:	00 
  4a7662:	bf 2a 00 00 00       	mov    edi,0x2a
  4a7667:	e8 dc b7 ff ff       	call   4a2e48
  4a766c:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4a7670:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a7675:	0f 84 52 01 00 00    	je     4a77cd
  4a767b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a767f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a7682:	48 83 c0 18          	add    rax,0x18
  4a7686:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a7689:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a768d:	48 89 d7             	mov    rdi,rdx
  4a7690:	ff d0                	call   rax
  4a7692:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a7696:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  4a769b:	0f 84 2c 01 00 00    	je     4a77cd
  4a76a1:	e8 ce f8 ff ff       	call   4a6f74
  4a76a6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  4a76a9:	e8 c6 f8 ff ff       	call   4a6f74
  4a76ae:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4a76b1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a76b5:	c6 00 20             	mov    BYTE PTR [rax],0x20
  4a76b8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a76bc:	c6 40 01 00          	mov    BYTE PTR [rax+0x1],0x0
  4a76c0:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4a76c3:	89 c2                	mov    edx,eax
  4a76c5:	c1 ea 18             	shr    edx,0x18
  4a76c8:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4a76cb:	c1 e0 18             	shl    eax,0x18
  4a76ce:	09 c2                	or     edx,eax
  4a76d0:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4a76d3:	25 00 ff ff 00       	and    eax,0xffff00
  4a76d8:	09 d0                	or     eax,edx
  4a76da:	f7 d0                	not    eax
  4a76dc:	05 99 23 6d 2e       	add    eax,0x2e6d2399
  4a76e1:	89 c2                	mov    edx,eax
  4a76e3:	81 f2 cf 23 6d 2e    	xor    edx,0x2e6d23cf
  4a76e9:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a76ed:	89 50 11             	mov    DWORD PTR [rax+0x11],edx
  4a76f0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a76f3:	89 c2                	mov    edx,eax
  4a76f5:	c1 ea 18             	shr    edx,0x18
  4a76f8:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a76fb:	c1 e0 18             	shl    eax,0x18
  4a76fe:	09 c2                	or     edx,eax
  4a7700:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a7703:	25 00 ff ff 00       	and    eax,0xffff00
  4a7708:	09 d0                	or     eax,edx
  4a770a:	f7 d0                	not    eax
  4a770c:	05 99 23 6d 2e       	add    eax,0x2e6d2399
  4a7711:	89 c2                	mov    edx,eax
  4a7713:	81 f2 cf 23 6d 2e    	xor    edx,0x2e6d23cf
  4a7719:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a771d:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  4a7720:	e9 81 00 00 00       	jmp    4a77a6
  4a7725:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  4a772c:	00 
  4a772d:	bf 20 00 00 00       	mov    edi,0x20
  4a7732:	e8 11 b7 ff ff       	call   4a2e48
  4a7737:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4a773b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a7740:	0f 84 87 00 00 00    	je     4a77cd
  4a7746:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a774a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a774d:	48 83 c0 18          	add    rax,0x18
  4a7751:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a7754:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a7758:	48 89 d7             	mov    rdi,rdx
  4a775b:	ff d0                	call   rax
  4a775d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a7761:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4a7766:	74 65                	je     4a77cd
  4a7768:	e8 07 f8 ff ff       	call   4a6f74
  4a776d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  4a7770:	e8 ff f7 ff ff       	call   4a6f74
  4a7775:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4a7778:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a777c:	c6 00 20             	mov    BYTE PTR [rax],0x20
  4a777f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a7783:	c6 40 01 00          	mov    BYTE PTR [rax+0x1],0x0
  4a7787:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4a778a:	89 c2                	mov    edx,eax
  4a778c:	f7 d2                	not    edx
  4a778e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a7792:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  4a7795:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a7798:	89 c2                	mov    edx,eax
  4a779a:	f7 d2                	not    edx
  4a779c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a77a0:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  4a77a3:	eb 01                	jmp    4a77a6
  4a77a5:	90                   	nop
  4a77a6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4a77aa:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4a77ad:	89 10                	mov    DWORD PTR [rax],edx
  4a77af:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4a77b3:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4a77b6:	89 10                	mov    DWORD PTR [rax],edx
  4a77b8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4a77bc:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a77c0:	48 89 10             	mov    QWORD PTR [rax],rdx
  4a77c3:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  4a77ca:	eb 01                	jmp    4a77cd
  4a77cc:	90                   	nop
  4a77cd:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  4a77d1:	75 26                	jne    4a77f9
  4a77d3:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a77d8:	74 1f                	je     4a77f9
  4a77da:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a77de:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a77e1:	48 83 c0 10          	add    rax,0x10
  4a77e5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a77e8:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a77ec:	48 89 d7             	mov    rdi,rdx
  4a77ef:	ff d0                	call   rax
  4a77f1:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a77f8:	00 
  4a77f9:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a77fc:	c9                   	leave
  4a77fd:	c3                   	ret
