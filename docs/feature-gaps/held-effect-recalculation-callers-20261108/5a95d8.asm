  5a95d8:	55                   	push   rbp
  5a95d9:	48 89 e5             	mov    rbp,rsp
  5a95dc:	48 83 ec 30          	sub    rsp,0x30
  5a95e0:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5a95e4:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5a95e7:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  5a95ea:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  5a95ee:	7f 0a                	jg     5a95fa
  5a95f0:	b8 00 00 00 00       	mov    eax,0x0
  5a95f5:	e9 47 02 00 00       	jmp    5a9841
  5a95fa:	c7 45 ec 5e 01 00 00 	mov    DWORD PTR [rbp-0x14],0x15e
  5a9601:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9605:	48 89 c7             	mov    rdi,rax
  5a9608:	e8 e1 08 f1 ff       	call   4b9eee
  5a960d:	85 c0                	test   eax,eax
  5a960f:	0f 95 c0             	setne  al
  5a9612:	84 c0                	test   al,al
  5a9614:	74 68                	je     5a967e
  5a9616:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a961a:	48 89 c7             	mov    rdi,rax
  5a961d:	e8 e6 08 f1 ff       	call   4b9f08
  5a9622:	89 c2                	mov    edx,eax
  5a9624:	48 8b 05 9d 4e 8e 01 	mov    rax,QWORD PTR [rip+0x18e4e9d]        # 1e8e4c8
  5a962b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5a9632:	89 d6                	mov    esi,edx
  5a9634:	48 89 c7             	mov    rdi,rax
  5a9637:	e8 00 b9 f2 ff       	call   4d4f3c
  5a963c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5a9640:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  5a9645:	74 37                	je     5a967e
  5a9647:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5a964b:	0f b6 80 68 02 00 00 	movzx  eax,BYTE PTR [rax+0x268]
  5a9652:	0f b6 c0             	movzx  eax,al
  5a9655:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5a9658:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  5a965c:	7e 20                	jle    5a967e
  5a965e:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5a9661:	ba 01 00 00 00       	mov    edx,0x1
  5a9666:	89 c6                	mov    esi,eax
  5a9668:	48 8b 05 59 4e 8e 01 	mov    rax,QWORD PTR [rip+0x18e4e59]        # 1e8e4c8
  5a966f:	48 8d b8 f0 6f 12 00 	lea    rdi,[rax+0x126ff0]
  5a9676:	e8 d3 9b 53 00       	call   ae324e
  5a967b:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5a967e:	83 7d d4 04          	cmp    DWORD PTR [rbp-0x2c],0x4
  5a9682:	0f 87 59 01 00 00    	ja     5a97e1
  5a9688:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5a968b:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5a9692:	00
  5a9693:	48 8d 05 0e df dd 00 	lea    rax,[rip+0xdddf0e]        # 13875a8
  5a969a:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5a969d:	48 63 d0             	movsxd rdx,eax
  5a96a0:	48 8d 05 01 df dd 00 	lea    rax,[rip+0xdddf01]        # 13875a8
  5a96a7:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5a96ab:	ff e0                	jmp    rax
  5a96ad:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a96b1:	8b 80 14 18 00 00    	mov    eax,DWORD PTR [rax+0x1814]
  5a96b7:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  5a96ba:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5a96bd:	7f 1e                	jg     5a96dd
  5a96bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a96c3:	8b 80 14 18 00 00    	mov    eax,DWORD PTR [rax+0x1814]
  5a96c9:	89 c2                	mov    edx,eax
  5a96cb:	03 55 d0             	add    edx,DWORD PTR [rbp-0x30]
  5a96ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a96d2:	89 90 14 18 00 00    	mov    DWORD PTR [rax+0x1814],edx
  5a96d8:	e9 0b 01 00 00       	jmp    5a97e8
  5a96dd:	b8 00 00 00 00       	mov    eax,0x0
  5a96e2:	e9 5a 01 00 00       	jmp    5a9841
  5a96e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a96eb:	0f b7 80 18 18 00 00 	movzx  eax,WORD PTR [rax+0x1818]
  5a96f2:	98                   	cwde
  5a96f3:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  5a96f6:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5a96f9:	7f 25                	jg     5a9720
  5a96fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a96ff:	0f b7 80 18 18 00 00 	movzx  eax,WORD PTR [rax+0x1818]
  5a9706:	89 c2                	mov    edx,eax
  5a9708:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5a970b:	8d 04 02             	lea    eax,[rdx+rax*1]
  5a970e:	89 c2                	mov    edx,eax
  5a9710:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9714:	66 89 90 18 18 00 00 	mov    WORD PTR [rax+0x1818],dx
  5a971b:	e9 c8 00 00 00       	jmp    5a97e8
  5a9720:	b8 00 00 00 00       	mov    eax,0x0
  5a9725:	e9 17 01 00 00       	jmp    5a9841
  5a972a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a972e:	8b 80 1c 18 00 00    	mov    eax,DWORD PTR [rax+0x181c]
  5a9734:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  5a9737:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5a973a:	7f 1e                	jg     5a975a
  5a973c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9740:	8b 80 1c 18 00 00    	mov    eax,DWORD PTR [rax+0x181c]
  5a9746:	89 c2                	mov    edx,eax
  5a9748:	03 55 d0             	add    edx,DWORD PTR [rbp-0x30]
  5a974b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a974f:	89 90 1c 18 00 00    	mov    DWORD PTR [rax+0x181c],edx
  5a9755:	e9 8e 00 00 00       	jmp    5a97e8
  5a975a:	b8 00 00 00 00       	mov    eax,0x0
  5a975f:	e9 dd 00 00 00       	jmp    5a9841
  5a9764:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9768:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  5a976f:	98                   	cwde
  5a9770:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  5a9773:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5a9776:	7f 22                	jg     5a979a
  5a9778:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a977c:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  5a9783:	89 c2                	mov    edx,eax
  5a9785:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5a9788:	8d 04 02             	lea    eax,[rdx+rax*1]
  5a978b:	89 c2                	mov    edx,eax
  5a978d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9791:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  5a9798:	eb 4e                	jmp    5a97e8
  5a979a:	b8 00 00 00 00       	mov    eax,0x0
  5a979f:	e9 9d 00 00 00       	jmp    5a9841
  5a97a4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a97a8:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  5a97af:	98                   	cwde
  5a97b0:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  5a97b3:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5a97b6:	7f 22                	jg     5a97da
  5a97b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a97bc:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  5a97c3:	89 c2                	mov    edx,eax
  5a97c5:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5a97c8:	8d 04 02             	lea    eax,[rdx+rax*1]
  5a97cb:	89 c2                	mov    edx,eax
  5a97cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a97d1:	66 89 90 22 18 00 00 	mov    WORD PTR [rax+0x1822],dx
  5a97d8:	eb 0e                	jmp    5a97e8
  5a97da:	b8 00 00 00 00       	mov    eax,0x0
  5a97df:	eb 60                	jmp    5a9841
  5a97e1:	b8 00 00 00 00       	mov    eax,0x0
  5a97e6:	eb 59                	jmp    5a9841
  5a97e8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a97ec:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a97f2:	48 89 c7             	mov    rdi,rax
  5a97f5:	e8 7c 41 06 00       	call   60d976
  5a97fa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a97fe:	48 89 c7             	mov    rdi,rax
  5a9801:	e8 78 a2 01 00       	call   5c3a7e
  5a9806:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a980a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9810:	48 89 c7             	mov    rdi,rax
  5a9813:	e8 04 db 05 00       	call   60731c
  5a9818:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a981c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9822:	48 89 c7             	mov    rdi,rax
  5a9825:	e8 84 43 06 00       	call   60dbae
  5a982a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a982e:	48 05 d8 14 00 00    	add    rax,0x14d8
  5a9834:	48 89 c7             	mov    rdi,rax
  5a9837:	e8 26 d8 02 00       	call   5d7062
  5a983c:	b8 01 00 00 00       	mov    eax,0x1
  5a9841:	c9                   	leave
  5a9842:	c3                   	ret
